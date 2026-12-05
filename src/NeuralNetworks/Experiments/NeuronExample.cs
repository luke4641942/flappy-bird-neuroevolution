using NeuralNetworks.Engine;
using NeuralNetworks.Visualization;
using ScottPlot;
using Generate = MathNet.Numerics.Generate; // ScottPlot also has a Generate class

namespace NeuralNetworks.Experiments;

/// <summary>
/// Video 52:52–1:09:02: backprop by hand through a single neuron, o = tanh(x1*w1 + x2*w2 + b).
/// </summary>
public static class NeuronExample
{
    // Same idea as ManualBackprop: bundle the neuron's Values so every method can reach them.
    // TODO: add the Values you need as you go (inputs, weights, bias, and the in-between steps).
    private record Neuron(
    Value X1, Value X2, Value W1, Value W2, Value B,
    Value X1W1, Value X2W2, Value Sum, Value N, Value O);

    /// <summary>The video's plt.plot(np.arange(-5, 5, 0.2), np.tanh(...)): shows tanh's S shape.</summary>
    private static void PlotTanh()
    {
        double[] xs = Generate.LinearRange(-5, 0.2, 4.8); // np.arange(-5, 5, 0.2)
        double[] ys = xs.Select(Math.Tanh).ToArray();     // np.tanh(xs)

        var plt = new Plot();
        plt.Add.Scatter(xs, ys);
        plt.SavePng("tanh.png", 600, 400);
        Console.WriteLine("Saved tanh.png");
    }

    /// <summary>Forward pass: build the neuron and return its Values.</summary>
    private static Neuron Build()
    {
        // TODO: inputs x1, x2
        // TODO: weights w1, w2
        // TODO: bias b
        // TODO: x1*w1 + x2*w2 + b, labelled step by step like the video
        // TODO: o = n.Tanh();

        // inputs x1, x2
        var x1 = new Value(2.0, label: "x1");
        var x2 = new Value(0.0, label: "x2");

        // weights w1, w2
        var w1 = new Value(-3.0, label: "w1");
        var w2 = new Value(1.0, label: "w2");

        // bias of the neuron
        var b = new Value(6.8813735870195432, label: "b");

        // compute the neuron's output o = tanh(x1*w1 + x2*w2 + b)
        var x1w1 = x1 * w1;
        x1w1.Label = "x1*w1";
        var x2w2 = x2 * w2;
        x2w2.Label = "x2*w2";
        var sum = x1w1 + x2w2;
        sum.Label = "sum";
        var sumWithBias = sum + b;
        sumWithBias.Label = "n";

        // Testing exp and pow functions
        var expTest = Value.exp(2 * sumWithBias);

        // apply activation function (tanh) to the sum with bias to get the final output
        var o = (expTest - 1) / (expTest + 1);
        o.Label = "o";

        GraphDrawer.Save(o, "docs/images/neuron_firstpass.png");

        return new Neuron(x1, x2, w1, w2, b, x1w1, x2w2, sum, sumWithBias, o);
    }

    /// <summary>Fill in every Grad by hand, working backwards from o.</summary>
    private static void ManualGradients(Neuron n)
    {
        // TODO: o.Grad = 1.0, then work backwards through tanh, +, and *
        
        // // Parent Node so gradient = 1
        // n.O.Grad = 1.0; // dL/dO = 1
         
        // // Behind a Tanh node so gradient is the derivative of tanh, which is 1 - tanh^2(n)
        // n.N.Grad = 1-Math.Pow(n.O.Data, 2); // 0.5

        // // Behind a Plus node, so gradient is parent gradient * 1
        // n.Sum.Grad = n.N.Grad * 1; // 0.5
        // n.B.Grad = n.Sum.Grad * 1; // 0.5

        // // Behind a Plus node, so gradient is parent gradient * 1
        // n.X1W1.Grad = n.Sum.Grad * 1; // 0.5
        // n.X2W2.Grad = n.Sum.Grad * 1; // 0.5

        // // Behind a Multiply node, so gradient is parent gradient * other child
        // n.X1.Grad = n.X1W1.Grad * n.W1.Data; // -1.5
        // n.W1.Grad = n.X1W1.Grad * n.X1.Data; // 1.0
        // n.X2.Grad = n.X2W2.Grad * n.W2.Data; // 0.5
        // n.W2.Grad = n.X2W2.Grad * n.X2.Data; // 0.0



        // n.O.Grad = 1.0; // Set base case for backpropagation
        // n.O.Backward(); // dL/dO = 1
        // n.N.Backward(); // dL/dN = dL/dO * dO/dN
        // n.Sum.Backward(); // dL/dSum = dL/dN * dN
        // n.B.Backward(); // dL/dB = dL/dSum * dSum/dB
        // n.X1W1.Backward(); // dL/dX1W1 = dL/dSum * dSum/dX1W1
        // n.X2W2.Backward(); // dL/dX2W2 = dL/dSum * dSum/dX2W2
        // n.X1.Backward(); // dL/dX1 = dL/dX1W1 * dX1W1/dX1
        // n.W1.Backward(); // dL/dW1 = dL/dX1W1 * dX1W1/dW1
        // n.X2.Backward(); // dL/dX2 = dL/dX2W2 * dX2W2/dX2
        // n.W2.Backward(); // dL/dW2 = dL/dX2W2 * dX2W2/dW2


        n.O.BackwardPass(); // Automatically compute gradients for all nodes in the computation graph


    }

    public static void Run()
    {
        PlotTanh();

        var neuron = Build();
        Console.WriteLine($"Neuron output: {neuron.O.Data}");
        ManualGradients(neuron);
        GraphDrawer.Save(neuron.O, "docs/images/neuron_backprop.png");
    }
}
