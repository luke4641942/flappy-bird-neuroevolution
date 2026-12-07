using NeuralNetworks.Nn;
using FlappyBird.Game;
using NeuralNetworks.Engine;
namespace FlappyBird.Ai;

/// <summary>
/// A bird's brain: your Mlp from Learning Micrograd, deciding "flap or don't" each frame.
/// </summary>
public class Brain
{
    public Mlp Mlp { get; }
    public Brain()
    {
        Mlp = new Mlp(4, [6, 1]);
    }

    public Brain Clone()
    {
        var clone = new Brain();
        var parameters = Mlp.Parameters();
        var cloneParameters = clone.Mlp.Parameters();
        for (int i = 0; i < parameters.Length; i++)
        {
            cloneParameters[i].Data = parameters[i].Data;
        }
        return clone;
    }

    public bool ShouldFlap(Bird bird, World world)
    {
        // 1. Find the pipe the bird needs to get to
        var nextPipe = world.NextPipe();
        // 2. Build the inputs array
        double[] inputs = new double[]
        {
            bird.Y / World.Height,                          // Height 
            bird.Velocity / World.MaxFallSpeed,             // Speed
            (nextPipe.X - World.BirdX) / World.Width,            // Distance
            (nextPipe.GapY - bird.Y) / World.Height         // Gap
        };

        // 3. Run the Mlp
        var outputs = Mlp.Call(inputs.Select(x => new Value(x)).ToArray());
        return outputs[0].Data > 0; // flap if output > 0
    }

    public void Mutate(double rate, double strength)
    {
        var parameters = Mlp.Parameters();
        foreach (var param in parameters)
        {
            if (Random.Shared.NextDouble() < rate)
            {
                param.Data += (Random.Shared.NextDouble() * 2 - 1) * strength; // ±strength
            }
        }
        
    }
}

/**
    * 1. The Mlp is a simple feedforward neural network with one hidden layer of 6 neurons.
    * 2. The inputs are normalized to [0, 1] or [-1, 1] ranges for better learning.
    * 3. The output is a single value; if it's greater than 0, the bird should flap.
    * 4. The Clone method creates a deep copy of the brain, useful for genetic algorithms.
    * 5. The Mutate method randomly alters the weights and biases of the Mlp to introduce variation.
*/
