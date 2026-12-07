using FlappyBird.Game;

namespace FlappyBird.Ai;

/// <summary>
/// The genetic algorithm: a crowd of birds, each with its own brain.
/// When every bird is dead, the best ones are copied and mutated to make the next generation.
/// </summary>
public class Population
{
    public record BirdBrain(Bird Bird, Brain Brain);
    private List<BirdBrain> BirdBrainPairs = [];
    public int Generation { get; private set; } = 0;
    public double BestScore { get; private set; } = 0;
    public int Size { get; }

    public Population(int size)
    {
        Size = size;
        BirdBrainPairs = Enumerable.Range(0, size).Select(_ => new BirdBrain(new Bird(), new Brain())).ToList();
    }

    public void Step(World world, float dt)
    {   
        foreach(var pair in BirdBrainPairs)
        {
            if (pair.Bird.IsAlive)
            {
                // Determine if bird should flap or not
                if (pair.Brain.ShouldFlap(pair.Bird, world)) pair.Bird.Flap();
            }
        }

        world.Update(dt, BirdBrainPairs.Select(pair => pair.Bird));
    }

    public bool AllDead() => BirdBrainPairs.All(pair => !pair.Bird.IsAlive);

    public void NextGeneration()
    {
        // 1. Rank the birds on survival time 
        List<BirdBrain> ranked = BirdBrainPairs.OrderByDescending(pair => pair.Bird.TimeAlive).ToList();

        // 2. Find the Elite 
        int eliteCount = Math.Max(1, Size / 10);
        List<Brain> elites = ranked.Take(eliteCount).Select(pair => pair.Brain).ToList();

        // 3. Respawn elite parents with fresh birds
        List<BirdBrain> nextGeneration = new List<BirdBrain>();
        foreach (var elite in elites)
        {
            nextGeneration.Add(new BirdBrain(new Bird(), elite.Clone()));
        }

        // 4. Mutate childern and add to the list until full 
        while(nextGeneration.Count < Size)
        {
            Brain eliteBrain = elites[Random.Shared.Next(elites.Count)];
            Brain mutatedBrain = eliteBrain.Clone();
            mutatedBrain.Mutate(0.1, 0.5); //10% change of weight change by up to 0.5 (+-)
            nextGeneration.Add(new BirdBrain(new Bird(), mutatedBrain));
        }

        // 5. Swap in next generation
        BirdBrainPairs = nextGeneration;
        Generation++;
    }
}
