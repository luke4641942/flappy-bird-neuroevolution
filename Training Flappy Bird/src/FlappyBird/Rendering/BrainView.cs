// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

using System.Globalization;
using System.Numerics;
using FlappyBird.Ai;
using FlappyBird.Game;
using NeuralNetworks.Nn;
using Raylib_cs;

namespace FlappyBird.Rendering;

/// <summary>
/// Two views into a brain while the game plays:
///   1. A panel to the right of the game drawing the network: inputs -> hidden -> flap.
///   2. A decision map: the sky is tinted green wherever this brain would flap if the bird were there.
/// Both read the weights straight out of your Mlp, but run the maths on plain doubles
/// (no Value objects), so thousands of map cells per frame stay cheap.
/// </summary>
public static class BrainView
{
    public const int PanelWidth = 360;

    private static readonly Color PanelBackground = new(19, 34, 48, 255);
    private static readonly Color NodeBase = new(34, 56, 74, 255);
    private static readonly Color NodeOutline = new(207, 224, 236, 255);
    private static readonly Color Positive = new(47, 127, 224, 255); // blue: positive weight / negative activation
    private static readonly Color Negative = new(232, 87, 63, 255);  // red: negative weight
    private static readonly Color Fires = new(255, 160, 40, 255);    // orange: neuron firing positive
    private static readonly Color Text = new(217, 230, 239, 255);
    private static readonly Color Dim = new(140, 160, 175, 255);
    private static readonly Color FlapTint = new(40, 210, 110, 95);

    private static readonly string[] InputNames = ["height", "speed", "distance", "gap"];

    // ---------------------------------------------------------------- maths

    /// <summary>
    /// The 4 inputs, exactly as Brain.ShouldFlap builds them (keep the two in sync!),
    /// but for a bird at any x, so the decision map can ask "what if the bird were here?".
    /// </summary>
    public static double[] Inputs(float birdX, float birdY, float velocity, Pipe nextPipe) =>
    [
        birdY / World.Height,
        velocity / World.MaxFallSpeed,
        (nextPipe.X - birdX) / World.Width,
        (nextPipe.GapY - birdY) / World.Height,
    ];

    /// <summary>
    /// Runs the network on plain doubles and returns every layer's activations:
    /// [0] = inputs, [1] = hidden layer, [2] = output. Same maths as Neuron.Call: tanh(w·x + b).
    /// </summary>
    public static double[][] Forward(Mlp mlp, double[] inputs)
    {
        var layers = new double[mlp.Layers.Length + 1][];
        layers[0] = inputs;
        for (int l = 0; l < mlp.Layers.Length; l++)
        {
            var neurons = mlp.Layers[l].Neurons;
            var outputs = new double[neurons.Length];
            for (int j = 0; j < neurons.Length; j++)
            {
                double sum = neurons[j].B.Data;
                for (int i = 0; i < neurons[j].W.Length; i++)
                    sum += neurons[j].W[i].Data * layers[l][i];
                outputs[j] = Math.Tanh(sum);
            }
            layers[l + 1] = outputs;
        }
        return layers;
    }

    // ---------------------------------------------------------------- decision map

    /// <summary>
    /// Tints every 10x10 cell of sky where the brain would flap if the bird were in that cell
    /// (moving at the given speed: the speed it had when it last decided). Call it before the pipes are drawn.
    /// </summary>
    public static void DrawDecisionMap(Brain brain, float velocity, World world)
    {
        const int cell = 10;
        for (int y = 0; y < World.Height; y += cell)
        {
            int runStart = -1; // join neighbouring flap cells into one rectangle: far fewer draw calls
            for (int x = 0; x <= World.Width; x += cell)
            {
                bool flap = false;
                if (x < World.Width)
                {
                    float cx = x + cell / 2f, cy = y + cell / 2f;
                    var pipe = world.Pipes.FirstOrDefault(p => p.Right > cx - World.BirdRadius);
                    flap = pipe is not null &&
                           Forward(brain.Mlp, Inputs(cx, cy, velocity, pipe))[^1][0] > 0;
                }

                if (flap && runStart < 0) runStart = x;
                if (!flap && runStart >= 0)
                {
                    Raylib.DrawRectangle(runStart, y, x - runStart, cell, FlapTint);
                    runStart = -1;
                }
            }
        }
    }

    // ---------------------------------------------------------------- brain panel

    /// <summary>Draws the network panel to the right of the game. featured = null shows an empty panel.</summary>
    /// <summary>
    /// Draws the network panel to the right of the game.
    /// decision = the activations from the moment the brain last decided (see Decide), so the panel
    /// shows what the bird actually did, not a re-run on the state after it flapped.
    /// flapGlow (0..1) keeps the flap neuron lit for a moment after a flap, so it's visible on screen.
    /// </summary>
    public static void DrawPanel(Mlp mlp, double[][]? decision, float flapGlow, string title, string subtitle, bool mapOn)
    {
        int left = World.Width;
        Raylib.DrawRectangle(left, 0, PanelWidth, World.Height, PanelBackground);
        Raylib.DrawText(title, left + 20, 18, 24, Text);
        Raylib.DrawText(subtitle, left + 20, 48, 16, Dim);

        if (decision is not null) DrawNetwork(mlp, decision, flapGlow, left);

        DrawLegend(left, mapOn);
    }

    /// <summary>
    /// Runs the brain on the bird's current state and returns every layer's activations.
    /// Call it right before Brain.ShouldFlap, with the same state, to capture the decision being made.
    /// </summary>
    public static double[][] Decide(Brain brain, Bird bird, World world) =>
        Forward(brain.Mlp, Inputs(World.BirdX, bird.Y, bird.Velocity, world.NextPipe()));

    private static void DrawNetwork(Mlp mlp, double[][] acts, float flapGlow, int left)
    {
        const float top = 100, bottom = 430, radius = 14;
        float[] columnX = [left + 110, left + 215, left + 310];

        // Node positions, layer by layer, spread evenly between top and bottom
        var pos = acts.Select((layer, l) => layer.Select((_, i) =>
            new Vector2(columnX[l], layer.Length == 1
                ? (top + bottom) / 2
                : top + (bottom - top) * i / (layer.Length - 1))).ToArray()).ToArray();

        // Edges first, so the nodes sit on top. Colour = sign of the weight, thickness = its size,
        // brightness = how strongly the neuron feeding it is firing right now.
        for (int l = 0; l < mlp.Layers.Length; l++)
        {
            var neurons = mlp.Layers[l].Neurons;
            for (int j = 0; j < neurons.Length; j++)
            {
                for (int i = 0; i < neurons[j].W.Length; i++)
                {
                    double w = neurons[j].W[i].Data;
                    float strength = 0.15f + 0.85f * (float)Math.Min(1, Math.Abs(acts[l][i]) * 1.5);
                    var colour = Raylib.Fade(w > 0 ? Positive : Negative, strength);
                    Raylib.DrawLineEx(pos[l][i], pos[l + 1][j], 1f + 3f * (float)Math.Min(1.5, Math.Abs(w)), colour);
                }
            }
        }

        // Nodes: orange when firing positive, blue when negative, brighter = stronger
        for (int l = 0; l < acts.Length; l++)
        {
            for (int i = 0; i < acts[l].Length; i++)
            {
                double a = acts[l][i];
                Raylib.DrawCircleV(pos[l][i], radius, NodeBase);
                Raylib.DrawCircleV(pos[l][i], radius, Raylib.Fade(a > 0 ? Fires : Positive, (float)Math.Min(1, Math.Abs(a))));
                Raylib.DrawCircleLinesV(pos[l][i], radius, NodeOutline);
            }
        }

        // Input names and their current values, to the left of the input nodes
        for (int i = 0; i < acts[0].Length; i++)
        {
            string name = i < InputNames.Length ? InputNames[i] : $"in {i}";
            string value = Signed(acts[0][i]);
            float right = pos[0][i].X - radius - 8;
            Raylib.DrawText(name, (int)right - Raylib.MeasureText(name, 18), (int)pos[0][i].Y - 16, 18, Text);
            Raylib.DrawText(value, (int)right - Raylib.MeasureText(value, 16), (int)pos[0][i].Y + 3, 16, Dim);
        }

        // The output: FLAP! when it's above 0 (the same rule as ShouldFlap).
        // A flap is a single 1/60 s frame, so the neuron stays lit (fading) for a moment afterwards.
        double output = acts[^1][0];
        var outPos = pos[^1][0];
        bool flapping = output > 0 || flapGlow > 0;
        if (flapGlow > 0)
        {
            Raylib.DrawCircleV(outPos, radius, Raylib.Fade(Fires, flapGlow));
            Raylib.DrawRing(outPos, radius + 3, radius + 7, 0, 360, 32, Raylib.Fade(Fires, flapGlow));
        }
        string word = flapping ? "FLAP!" : "wait";
        Raylib.DrawText(word, (int)outPos.X - Raylib.MeasureText(word, 22) / 2, (int)(outPos.Y + radius + 10), 22,
                        flapping ? Raylib.Fade(Fires, Math.Max(flapGlow, output > 0 ? 1 : 0)) : Dim);
        string outValue = Signed(output);
        Raylib.DrawText(outValue, (int)outPos.X - Raylib.MeasureText(outValue, 16) / 2, (int)(outPos.Y + radius + 36), 16, Dim);
    }

    /// <summary>
    /// "+0.52" / "-0.07". Rounds first, so a tiny negative like -0.001 shows as "+0.00"
    /// (.NET's "+0.00;-0.00" format would print "-+0.00" for it).
    /// </summary>
    private static string Signed(double value)
    {
        double rounded = Math.Round(value, 2) + 0.0; // + 0.0 turns -0.0 into 0.0
        return rounded.ToString("+0.00;-0.00;+0.00", CultureInfo.InvariantCulture);
    }

    private static void DrawLegend(int left, bool mapOn)
    {
        int x = left + 20, y = 470;
        Raylib.DrawLineEx(new Vector2(x, y + 8), new Vector2(x + 28, y + 8), 3, Positive);
        Raylib.DrawText("positive weight", x + 38, y, 16, Text);
        Raylib.DrawLineEx(new Vector2(x + 170, y + 8), new Vector2(x + 198, y + 8), 3, Negative);
        Raylib.DrawText("negative", x + 208, y, 16, Text);

        y += 28;
        Raylib.DrawCircle(x + 14, y + 8, 8, Fires);
        Raylib.DrawText("neuron firing +", x + 38, y, 16, Text);
        Raylib.DrawCircle(x + 184, y + 8, 8, Positive);
        Raylib.DrawText("firing -", x + 208, y, 16, Text);

        y += 28;
        Raylib.DrawRectangle(x + 4, y, 20, 16, new Color(40, 210, 110, 200));
        Raylib.DrawText(mapOn ? "sky: where this brain flaps" : "decision map off", x + 38, y, 16, Text);

        y += 28;
        Raylib.DrawText("[M] toggle decision map", x, y, 16, Dim);
    }
}
