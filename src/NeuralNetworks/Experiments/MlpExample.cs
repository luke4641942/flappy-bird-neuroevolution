using NeuralNetworks.Engine;
using NeuralNetworks.Nn;
using NeuralNetworks.Visualization;

namespace NeuralNetworks.Experiments;

/// <summary>
/// Video 1:43:55–1:51:04: build a small MLP and run one forward pass through it.
/// </summary>
public static class MlpExample
{
    public static void Run()
    {
        Value[] x = [2.0, 3.0, -1.0];         // Define 3 input neurons
        var n = new Mlp(3, [4, 4, 1]);        // Define 3 inputs into 2 layers of 4 neurons each, then 1 output neuron
        var output = n.Call(x)[0];            // n(x), taking the single output

        Console.WriteLine(output);            // a random number between -1 and 1 (weights are random)

        output.BackwardPass();
        GraphDrawer.Save(output, "mlp.svg");  // draw_dot(n(x)): a big graph, so SVG zooms better than PNG
    }
}
