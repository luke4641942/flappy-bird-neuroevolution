namespace NeuralNetworks.Nn;

using NeuralNetworks.Engine;

/// <summary>
/// One neuron: weights, a bias, and an activation function.
/// </summary>
public class Neuron
{
    // TODO
    public Value[] W { get; } // weights
    public Value B { get; } // bias
    public Neuron(int nin) // nin = number of inputs
    {
        W = Enumerable.Range(0, nin).Select(_ => new Value(RandomUniform(-1, 1))).ToArray();
        B = new Value(RandomUniform(-1, 1));
    }

    /// <summary>A random number between min and max, like Python's random.uniform.</summary>
    private static double RandomUniform(double min, double max) =>
        min + Random.Shared.NextDouble() * (max - min);

    public Value Call(Value[] x) // x = inputs
    {
        if (x.Length != W.Length)
            throw new ArgumentException($"Expected {W.Length} inputs, got {x.Length}");
        var act = W.Zip(x, (w, xi) => w * xi).Aggregate(B, (total, wx) => total + wx);
        return act.Tanh();
    }

    /// <summary>
    /// Every value this neuron can learn: its weights followed by its bias, e.g. [w1, w2, w3, b].
    /// </summary>
    public Value[] Parameters() => W.Append(B).ToArray();
}
