namespace NeuralNetworks.Nn;
using NeuralNetworks.Engine;

/// <summary>
/// A multi-layer perceptron: layers connected one after another.
/// </summary>
public class Mlp
{
    // TODO
    public int[] Sz { get; } // the number of neurons in each layer
    public Layer[] Layers { get; } // the layers of the MLP

    public Mlp(int nin, int[] nouts) // nin = number of inputs, nouts = number of outputs for each layer
    {
        Sz = [nin, .. nouts];
        Layers = Enumerable.Range(0, nouts.Length).Select(i => new Layer(Sz[i], Sz[i + 1])).ToArray();
    }

    public Value[] Call(Value[] x) // x = inputs
    {
        return Layers.Aggregate(x, (inputs, layer) => layer.Call(inputs));
    }

    /// <summary>
    /// Every value the whole network can learn: each layer's parameters joined into one flat array.
    /// This is the list training loops over to nudge each weight and bias.
    /// </summary>
    public Value[] Parameters() => Layers.SelectMany(layer => layer.Parameters()).ToArray();
}
