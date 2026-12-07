using NeuralNetworks.Nn;

namespace FlappyBird.Ai;

/// <summary>
/// A bird's brain: your Mlp from Learning Micrograd, deciding "flap or don't" each frame.
/// </summary>
public class Brain
{
    // TODO: an Mlp, e.g. new Mlp(4, [6, 1])
    //   inputs (scale each to roughly -1..1 so tanh doesn't saturate):
    //     1. bird Y / World.Height
    //     2. bird Velocity / some max speed
    //     3. horizontal distance to the next pipe / World.Width
    //     4. (next pipe GapY - bird Y) / World.Height
    //   output: one value in -1..1 from tanh -> flap if > 0

    // TODO: bool ShouldFlap(double[] inputs)

    // TODO: Brain Clone(): a new Brain with the same weights (copy each Parameters()[i].Data)

    // TODO: void Mutate(double rate, double strength): for each parameter, with probability `rate`,
    //       add a small random number (e.g. ± strength) to its Data
}
