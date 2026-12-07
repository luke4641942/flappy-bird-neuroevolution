namespace NeuralNetworks.Nn;
using NeuralNetworks.Engine;

/// <summary>
/// A layer of neurons that all receive the same inputs.
/// </summary>
public class Layer
{
    // TODO

    public Neuron[] Neurons { get; } // the neurons in this layer
    public Layer(int nin, int nout) // nin = number of inputs, nout = number of outputs
    {
        Neurons = Enumerable.Range(0, nout).Select(_ => new Neuron(nin)).ToArray();
    }

    public Value[] Call(Value[] x) // x = inputs
    {
        return Neurons.Select(n => n.Call(x)).ToArray();
    }

    /// <summary>
    /// Every value this layer can learn: each neuron's parameters joined into one flat array,
    /// e.g. [w1, w2, b, w3, w4, b'] for two neurons.
    /// </summary>
    public Value[] Parameters() => Neurons.SelectMany(n => n.Parameters()).ToArray();
}
