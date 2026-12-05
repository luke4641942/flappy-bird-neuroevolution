using NeuralNetworks.Engine;
using NeuralNetworks.Visualization;

namespace NeuralNetworks.Experiments;

/// <summary>
/// Video 32:10–52:52: backprop by hand on L = (a*b + c) * f, then one nudge step.
/// </summary>
public static class ManualBackprop
{
    // In the notebook, a..L are globals every cell can see.
    // In C#, we bundle them into one object so every method can reach them.
    private record Graph(Value A, Value B, Value C, Value E, Value D, Value F, Value L);

    /// <summary>Forward pass: builds L = (a*b + c) * f. h nudges a, for the numerical gradient.</summary>
    private static Graph Build(double h = 0.0)
    {
        var a = new Value(2.0 + h, label: "a");
        var b = new Value(-3.0, label: "b");
        var c = new Value(10.0, label: "c");
        var e = a * b;
        e.Label = "e";
        var d = e + c;
        d.Label = "d";
        var f = new Value(-2.0, label: "f");
        var L = d * f;
        L.Label = "L";
        return new Graph(a, b, c, e, d, f, L);
    }

    /// <summary>The video's lol(): estimate dL/da by nudging a by h.</summary>
    private static void NumericalGradient()
    {
        double h = 0.0001;
        double L1 = Build().L.Data;
        double L2 = Build(h).L.Data;
        Console.WriteLine($"dL/da ≈ {(L2 - L1) / h}"); // ≈ 6.000000000021544
    }

    /// <summary>Fill in every Grad by hand using the chain rule.</summary>
    private static void ManualGradients(Graph g)
    {
        // The chain rule tells us that if we want how x affects L (x -> x -> L),
        // we can multiply the gradients along the path from x to L.

        // Example:
        // If L is a walking man and x is a bike travelling twice his speed,
        // and x is a car travelling 3 times the speed of the bike,
        // then the car is travelling 6 times the speed of the man.

        // Chain rule: dL/dc = dL/dd * dd/dc

        // + Node: Local derivate of 1, so just routes the gradient to the children
        // * Node: Local derivate of the other child, so multiplies the parent gradient by the other child's value.

        g.L.Grad = 1.0;      // dL/dL = 1
        g.D.Grad = g.F.Data; // L = d * f, so dL/dd = f
        // TODO: F, E, C, A, B, following the video
    }

    /// <summary>One optimization step: move each input a little in the direction of its grad.</summary>
    private static void Nudge(Graph g, double step = 0.01)
    {
        // Gradients give us power to change the final outcome by incrimentally
        // changing the inputs. This is how we train neural networks.
        g.A.Data += step * g.A.Grad;
        g.B.Data += step * g.B.Grad;
        g.C.Data += step * g.C.Grad;
        g.F.Data += step * g.F.Grad;

        // Rerun the forward pass
        var e = g.A * g.B;
        var d = e + g.C;
        var L = d * g.F;
        Console.WriteLine($"L after nudge: {L.Data}");
    }

    public static void Run()
    {
        NumericalGradient();

        var g = Build();
        ManualGradients(g);
        GraphDrawer.Save(g.L, "graph.png");
        Nudge(g);
    }
}
