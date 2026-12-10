// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

using System.Globalization;
using System.Numerics;
using NeuralNetworks.Engine;
using NeuralNetworks.Visualization;
using Raylib_cs;

// Animates backprop through the lecture's single neuron, o = tanh(x1*w1 + x2*w2 + b),
// using the real Value class from NeuralNetworks. Nothing here is pre-computed: the backward
// pass calls each node's own Backward() one at a time, so what you see is your engine running.
//
//   dotnet run --project "Learning Micrograd/src/GradientFlow"
//
// Keys: Space = pause / resume, Right arrow = next step, R = restart

Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint);
Raylib.InitWindow(GradientFlow.Width, GradientFlow.Height, "Gradients flowing backwards");
Raylib.SetTargetFPS(60);

var animation = new GradientFlow();
while (!Raylib.WindowShouldClose())
{
    animation.Update(Raylib.GetFrameTime());
    Raylib.BeginDrawing();
    animation.Draw();
    Raylib.EndDrawing();
}
Raylib.CloseWindow();


class GradientFlow
{
    public const int Width = 1260, Height = 640;

    // Timing, in seconds
    private const float ColumnTime = 0.8f;  // forward pass: reveal one column of values
    private const float StepTime = 2.6f;    // backward pass: one node's Backward()
    private const float DoneTime = 6f;      // pause on the finished graph before starting again
    private const float PulseTime = 0.9f;   // how long the gradient dots take to travel an edge

    // Layout
    private const float BoxW = 160, BoxH = 78, OpRadius = 16;
    private const float Left = 130, ColumnSpacing = 240, AreaTop = 120, AreaBottom = 500;

    private static readonly Color Background = new(244, 248, 251, 255);
    private static readonly Color Ink = new(18, 34, 48, 255);
    private static readonly Color Muted = new(74, 93, 108, 255);
    private static readonly Color EdgeGrey = new(184, 200, 212, 255);
    private static readonly Color BoxOutline = new(159, 180, 195, 255);
    private static readonly Color Hot = new(255, 160, 40, 255);      // the node running Backward() right now
    private static readonly Color HotFill = new(255, 243, 223, 255);
    private static readonly Color Received = new(47, 127, 224, 255); // children that just received a gradient
    private static readonly Color GradRed = new(232, 87, 63, 255);

    private enum Phase { Forward, Backward, Done }

    private Value _root = null!;
    private List<Value> _nodes = [];
    private List<(Value Child, Value Parent)> _edges = [];
    private readonly Dictionary<Value, int> _column = [];
    private readonly Dictionary<Value, Vector2> _pos = [];
    private int _maxColumn;

    private List<Value> _backwardOrder = []; // output first: the order BackwardPass() would call them in
    private Phase _phase;
    private float _timer, _pulse;
    private int _columnsShown, _stepsDone;
    private Value? _active;
    private readonly HashSet<Value> _gradShown = [];
    private string _caption = "", _detail = "";
    private bool _paused;

    public GradientFlow()
    {
        Fonts.Load();
        Restart();
    }

    // ------------------------------------------------------------------ the neuron

    /// <summary>The lecture's neuron, built with your Value operators (fresh Values, so every Grad starts at 0).</summary>
    private static Value BuildNeuron()
    {
        var x1 = new Value(2.0, label: "x1");
        var x2 = new Value(0.0, label: "x2");
        var w1 = new Value(-3.0, label: "w1");
        var w2 = new Value(1.0, label: "w2");
        var b = new Value(6.8813735870195432, label: "b");

        var x1w1 = x1 * w1; x1w1.Label = "x1*w1";
        var x2w2 = x2 * w2; x2w2.Label = "x2*w2";
        var sum = x1w1 + x2w2; sum.Label = "sum";
        var n = sum + b; n.Label = "n";
        var o = n.Tanh(); o.Label = "o";
        return o;
    }

    private void Restart()
    {
        _root = BuildNeuron();
        var (nodes, edges) = GraphDrawer.Trace(_root); // the same graph walk you use for Graphviz
        var topo = Value.buildTopo(_root);              // inputs first, output last
        _nodes = topo.Where(nodes.Contains).ToList();
        _edges = edges.ToList();
        Layout(topo);

        // BackwardPass() walks the topo list backwards; inputs (no op) have nothing to pass back
        _backwardOrder = Enumerable.Reverse(topo).Where(v => v.Op != "").ToList();

        _phase = Phase.Forward;
        _timer = 0;
        _pulse = 1;
        _columnsShown = 1;
        _stepsDone = 0;
        _active = null;
        _gradShown.Clear();
        _caption = "Forward pass: each value is worked out from the values to its left";
        _detail = "";
    }

    /// <summary>
    /// Columns by distance from the output (o on the right, inputs on the left), then each column is
    /// ordered so children sit near the node they feed, in the order they were passed to the operator.
    /// </summary>
    private void Layout(List<Value> topo)
    {
        _column.Clear();
        _pos.Clear();

        var distance = new Dictionary<Value, int> { [_root] = 0 };
        foreach (var v in Enumerable.Reverse(topo)) // every parent is handled before its children
            foreach (var child in v.Prev)
                distance[child] = Math.Max(distance.GetValueOrDefault(child), distance[v] + 1);

        _maxColumn = distance.Values.Max();
        foreach (var (v, d) in distance) _column[v] = _maxColumn - d;

        for (int c = _maxColumn; c >= 0; c--)
        {
            var inColumn = _column.Where(kv => kv.Value == c).Select(kv => kv.Key)
                .OrderBy(v => _edges.Where(e => e.Child == v).Select(e => _pos[e.Parent].Y).DefaultIfEmpty(0).Average())
                .ThenBy(v => _edges.Where(e => e.Child == v).Select(e => e.Parent.Prev.ToList().IndexOf(v)).DefaultIfEmpty(0).Min())
                .ToList();

            for (int i = 0; i < inColumn.Count; i++)
                _pos[inColumn[i]] = new Vector2(Left + c * ColumnSpacing,
                                                AreaTop + (AreaBottom - AreaTop) * (i + 0.5f) / inColumn.Count);
        }
    }

    // ------------------------------------------------------------------ animation

    public void Update(float dt)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.R)) { Restart(); return; }
        if (Raylib.IsKeyPressed(KeyboardKey.Space)) _paused = !_paused;
        bool stepNow = Raylib.IsKeyPressed(KeyboardKey.Right);

        _pulse = Math.Min(1, _pulse + dt / PulseTime);
        if (!_paused) _timer += dt;

        float wait = _phase switch { Phase.Forward => ColumnTime, Phase.Backward => StepTime, _ => DoneTime };
        if (stepNow || _timer >= wait)
        {
            _timer = 0;
            Advance();
        }
    }

    private void Advance()
    {
        switch (_phase)
        {
            case Phase.Forward when _columnsShown <= _maxColumn:
                _columnsShown++;
                break;

            case Phase.Forward: // everything computed: seed the output's gradient
                _phase = Phase.Backward;
                _root.Grad = 1.0;
                _gradShown.Add(_root);
                _active = _root;
                _pulse = 1;
                _caption = $"Backward pass starts at the output: {_root.Label}.grad = 1";
                _detail = "(nudging o changes o by exactly the same amount)";
                break;

            case Phase.Backward when _stepsDone < _backwardOrder.Count:
                var node = _backwardOrder[_stepsDone++];
                node.Backward(); // your engine's own closure for this operation
                _gradShown.UnionWith(node.Prev);
                _active = node;
                _pulse = 0;
                (_caption, _detail) = Explain(node);
                break;

            case Phase.Backward:
                _phase = Phase.Done;
                _active = null;
                _caption = "Done: every grad says how much o moves if that value is nudged up";
                _detail = "w1.grad = 1, so raising w1 raises o.  x2 = 0, so w2.grad = 0: w2 had no effect.";
                break;

            case Phase.Done:
                Restart();
                break;
        }
    }

    /// <summary>A one-line explanation of the Backward() that just ran, with the real numbers.</summary>
    private static (string Caption, string Detail) Explain(Value node)
    {
        var kids = node.Prev.ToList();
        string g = F(node.Grad);
        return node.Op switch
        {
            "tanh" => ($"tanh: {kids[0].Label}.grad += (1 - {node.Label}^2) * {node.Label}.grad",
                       $"= (1 - {F(node.Data)}^2) * {g} = {F(kids[0].Grad)}"),
            "+" => ($"+ passes its gradient straight back to both inputs",
                    $"{kids[0].Label}.grad += {g}     {kids[^1].Label}.grad += {g}"),
            "*" => ($"* sends each input the OTHER input's data times the gradient",
                    $"{kids[0].Label}.grad += {F(kids[^1].Data)} * {g} = {F(kids[0].Grad)}     " +
                    $"{kids[^1].Label}.grad += {F(kids[0].Data)} * {g} = {F(kids[^1].Grad)}"),
            _ => ($"{node.Op} sends its gradient back to its inputs", ""),
        };
    }

    private static string F(double d) => d.ToString("0.0000", CultureInfo.InvariantCulture);

    // ------------------------------------------------------------------ drawing

    public void Draw()
    {
        Raylib.ClearBackground(Background);
        Fonts.Draw("Backpropagation through one neuron:  o = tanh(x1*w1 + x2*w2 + b)", 40, 24, 30, Ink, bold: true);
        Fonts.Draw("Built and run with the Value class from Learning Micrograd. Each step calls that node's real Backward().",
                   40, 66, 18, Muted);

        foreach (var (child, parent) in _edges) DrawEdge(child, parent);
        foreach (var v in _nodes) DrawNode(v);

        // Caption box
        Raylib.DrawRectangleRounded(new Rectangle(40, 530, Width - 80, 84), 0.25f, 8, Color.White);
        Raylib.DrawRectangleRoundedLinesEx(new Rectangle(40, 530, Width - 80, 84), 0.25f, 8, 1.5f, BoxOutline);
        Fonts.Draw(_caption, 60, 541, 23, Ink, bold: true);
        Fonts.Draw(_detail, 60, 578, 20, _phase == Phase.Backward ? GradRed : Muted);

        string keys = _paused ? "PAUSED   Space resume   Right step   R restart" : "Space pause   Right step   R restart";
        Fonts.Draw(keys, Width - 40 - Fonts.Measure(keys, 16), 98, 16, _paused ? Hot : Muted);
    }

    private bool Visible(Value v) => _phase != Phase.Forward || _column[v] < _columnsShown;

    /// <summary>Where edges into this node arrive: its op circle if it has one, otherwise its box.</summary>
    private Vector2 Inlet(Value v) => v.Op == ""
        ? _pos[v] with { X = _pos[v].X - BoxW / 2 }
        : _pos[v] with { X = _pos[v].X - BoxW / 2 - OpRadius - 10 };

    private void DrawEdge(Value child, Value parent)
    {
        var from = _pos[child] with { X = _pos[child].X + BoxW / 2 };
        var to = Inlet(parent) with { X = Inlet(parent).X - OpRadius };
        bool flowing = parent == _active && _pulse < 1;
        bool visible = Visible(child) && Visible(parent);

        var colour = flowing ? Hot : visible ? EdgeGrey : Raylib.Fade(EdgeGrey, 0.3f);
        Raylib.DrawLineBezier(from, to, flowing ? 4 : 2, colour);

        // The gradient travelling right-to-left, from the parent back to the child
        if (flowing)
        {
            for (int k = 0; k < 3; k++)
            {
                float t = 1 - Math.Clamp(_pulse * 1.4f - k * 0.2f, 0, 1);
                if (t is > 0 and < 1) Raylib.DrawCircleV(PointOnCurve(from, to, t), 7, Hot);
            }
        }
    }

    /// <summary>The point t (0..1) along Raylib's DrawLineBezier curve: x moves evenly, y eases in and out.</summary>
    private static Vector2 PointOnCurve(Vector2 a, Vector2 b, float t)
    {
        float ease = t < 0.5f ? 4 * t * t * t : 1 - MathF.Pow(-2 * t + 2, 3) / 2;
        return new Vector2(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * ease);
    }

    private void DrawNode(Value v)
    {
        var p = _pos[v];
        bool visible = Visible(v);
        bool hot = v == _active;
        bool received = _active is not null && _active.Prev.Contains(v) && _pulse >= 0.7f;
        float alpha = visible ? 1 : 0.25f;

        // Op circle (+, *, tanh) feeding the box, like your Graphviz drawings
        if (v.Op != "")
        {
            var c = Inlet(v);
            Raylib.DrawLineEx(c with { X = c.X + OpRadius }, p with { X = p.X - BoxW / 2 }, 2, Raylib.Fade(EdgeGrey, alpha));
            Raylib.DrawCircleV(c, OpRadius, Raylib.Fade(hot ? HotFill : Color.White, alpha));
            Raylib.DrawCircleLinesV(c, OpRadius, Raylib.Fade(hot ? Hot : BoxOutline, alpha));
            float size = v.Op.Length > 1 ? 11 : 22;
            Fonts.Draw(v.Op, c.X - Fonts.Measure(v.Op, size, bold: true) / 2, c.Y - size * 0.6f, size, Raylib.Fade(Ink, alpha), bold: true);
        }

        var box = new Rectangle(p.X - BoxW / 2, p.Y - BoxH / 2, BoxW, BoxH);
        Raylib.DrawRectangleRounded(box, 0.2f, 8, Raylib.Fade(hot ? HotFill : Color.White, alpha));
        Color outline = hot ? Hot : received ? Received : BoxOutline;
        Raylib.DrawRectangleRoundedLinesEx(box, 0.2f, 8, hot || received ? 3 : 1.5f, Raylib.Fade(outline, alpha));

        float x = box.X + 12, y = box.Y + 6;
        Fonts.Draw(v.Label, x, y, 19, Raylib.Fade(Ink, alpha), bold: true);
        Fonts.Draw(visible ? $"data {F(v.Data)}" : "data ?", x, y + 24, 17, Raylib.Fade(Ink, alpha));
        if (_gradShown.Contains(v))
            Fonts.Draw($"grad {F(v.Grad)}", x, y + 46, 17, GradRed, bold: true);
    }
}


/// <summary>
/// A clean system font instead of Raylib's built-in pixel font. Tries Verdana (macOS / Windows), then
/// DejaVu Sans (Linux), and falls back to the built-in font if none is found, so it still runs anywhere.
/// </summary>
static class Fonts
{
    private static Font _regular, _bold;

    private static readonly string[] RegularPaths =
    [
        "/System/Library/Fonts/Supplemental/Verdana.ttf",
        @"C:\Windows\Fonts\verdana.ttf",
        "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
    ];

    private static readonly string[] BoldPaths =
    [
        "/System/Library/Fonts/Supplemental/Verdana Bold.ttf",
        @"C:\Windows\Fonts\verdanab.ttf",
        "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf",
    ];

    /// <summary>Call once, after the window is open.</summary>
    public static void Load()
    {
        _regular = LoadFirst(RegularPaths);
        _bold = LoadFirst(BoldPaths, fallback: _regular);
    }

    private static Font LoadFirst(string[] paths, Font? fallback = null)
    {
        var path = paths.FirstOrDefault(File.Exists);
        if (path is null) return fallback ?? Raylib.GetFontDefault();

        // Rasterise big, then let the GPU scale it down smoothly: crisp at every size we draw
        var font = Raylib.LoadFontEx(path, 64, null, 0);
        Raylib.SetTextureFilter(font.Texture, TextureFilter.Bilinear);
        return font;
    }

    public static void Draw(string text, float x, float y, float size, Color colour, bool bold = false) =>
        Raylib.DrawTextEx(bold ? _bold : _regular, text, new Vector2(x, y), size, 0, colour);

    public static float Measure(string text, float size, bool bold = false) =>
        Raylib.MeasureTextEx(bold ? _bold : _regular, text, size, 0).X;
}
