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
    public IEnumerable<Bird> Birds => BirdBrainPairs.Select(pair => pair.Bird); // read-only view for drawing

    // ---- Claude added: pipe limit (curriculum) + current score ----
    public int PipeLimit { get; private set; } = 100;       // a generation ends early if a bird reaches this many pipes
    private const int MaxPipeLimit = 10000;                 // the limit doubles each time, but never past this
    private const int SurvivorsToRaiseLimit = 10;           // this many birds alive at the limit = level too easy
    public int CurrentScore => BirdBrainPairs.Max(pair => pair.Bird.Score); // best pipes passed this generation
    public int AliveCount => BirdBrainPairs.Count(pair => pair.Bird.IsAlive);

    // ---- Claude added: remember the best brain ever seen, so it can be saved to a file ----
    public Brain? BestBrain { get; private set; }
    public int BestBrainGeneration { get; private set; }

    /// <summary>Claude added: true once 10+ birds reach the maximum cap: the game is solved, so training stops.</summary>
    public bool TrainingComplete { get; private set; }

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

    /// <summary>Claude added: the generation is finished when everyone is dead OR a living bird hits the pipe limit.</summary>
    public bool GenerationOver() => AllDead() || BirdBrainPairs.Any(pair => pair.Bird.IsAlive && pair.Bird.Score >= PipeLimit);

    public void NextGeneration()
    {
        // Claude added: if this generation's champion beat the record, keep a copy of its brain
        var champion = BirdBrainPairs.OrderByDescending(pair => pair.Bird.Score).ThenByDescending(pair => pair.Bird.TimeAlive).First();
        if (champion.Bird.Score > BestScore || BestBrain is null)
        {
            BestScore = champion.Bird.Score;
            BestBrain = champion.Brain.Clone();
            BestBrainGeneration = Generation;
        }

        // Claude added: if lots of birds survived to the limit, the level is too easy, so raise it
        if (AliveCount >= SurvivorsToRaiseLimit)
        {
            if (PipeLimit >= MaxPipeLimit) TrainingComplete = true;                // already at the max and still too easy: solved
            else PipeLimit = Math.Min(PipeLimit * 2, MaxPipeLimit);               // 100, 200, 400 ... 6400, 10000
        }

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
