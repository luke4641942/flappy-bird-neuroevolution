namespace FlappyBird.Ai;

/// <summary>
/// The genetic algorithm: a crowd of birds, each with its own brain.
/// When every bird is dead, the best ones are copied and mutated to make the next generation.
/// </summary>
public class Population
{
    // TODO: List of (Bird, Brain) pairs, Generation number, BestScore

    // TODO: Step(World world, float dt): for each living bird, build its inputs, ask its brain, flap if told to

    // TODO: AllDead()

    // TODO: NextGeneration():
    //   1. sort by score (fitness)
    //   2. keep the top few unchanged ("elitism")
    //   3. fill the rest with mutated clones of the top birds
    //   4. new Birds, Generation++
}
