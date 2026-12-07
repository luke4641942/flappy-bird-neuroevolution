using ScottPlot;
using Generate = MathNet.Numerics.Generate; // ScottPlot also has a Generate class

namespace NeuralNetworks.Experiments;

/// <summary>
/// Plots f(x) = 3x^2 - 4x + 5, the first example function from the video.
/// </summary>
public static class DerivativePlot
{

    private static double F(double x) => 3 * x * x - 4 * x + 5;

    public static void Run()
    {
        double[] xs = Generate.LinearRange(-5, 0.25, 4.75);
        double[] ys = xs.Select(F).ToArray();

        var plt = new Plot();
        plt.Add.Scatter(xs, ys);
        plt.SavePng("plot.png", 600, 400);
        Console.WriteLine("Saved plot.png");
    }
}
