// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

namespace FlappyBird.Game;

/// <summary>
/// The game rules: constants, the pipes, spawning, scoring and collisions.
/// Has no drawing code, so training can run "headless" (no window) at full speed.
/// Update takes any number of birds: one for a human player, hundreds for the AI.
/// </summary>
public class World
{
    // Tweak these until the game feels right when you play it yourself.
    public const int Width = 800;
    public const int Height = 600;
    public const float Gravity = 1500f;      // pixels per second²
    public const float FlapStrength = -450f; // upward velocity after a flap
    public const float MaxFallSpeed = 700f;
    public const float PipeSpeed = 200f;     // pixels per second
    public const float PipeWidth = 70f;
    public const float GapSize = 160f;
    public const float PipeSpacing = 300f;   // horizontal distance between pipes
    public const float GapMargin = 60f;      // keep gaps at least this far from the top/bottom
    public const float BirdX = 150f;
    public const float BirdRadius = 15f;

    /// <summary>Use this as dt when training, so every run behaves identically regardless of frame rate.</summary>
    public const float FixedDt = 1f / 60f;

    private readonly Random _random;
    private readonly List<Pipe> _pipes = [];
    private int _pipesSpawned;
    public IReadOnlyList<Pipe> Pipes => _pipes;

    /// <summary>Pass a seed to get the same pipe layout every time (handy for comparing AI generations fairly).</summary>
    public World(int? seed = null)
    {
        _random = seed is int s ? new Random(s) : new Random();
        Reset();
    }

    public void Reset()
    {
        _pipes.Clear();
        _pipesSpawned = 0;
        SpawnPipe(Width + 100);
    }

    public void Update(float dt, IEnumerable<Bird> birds)
    {
        foreach (var pipe in _pipes) pipe.Update(dt);

        if (_pipes[^1].X < Width - PipeSpacing) SpawnPipe(_pipes[^1].X + PipeSpacing);
        _pipes.RemoveAll(p => p.Right < 0);

        var living = birds.Where(b => b.IsAlive).ToList();
        foreach (var bird in living)
        {
            bird.Update(dt);
            bool offScreen = bird.Y - BirdRadius < 0 || bird.Y + BirdRadius > Height;
            if (offScreen || _pipes.Any(p => p.Hits(bird))) bird.Kill();
        }

        // Score a pipe once its right edge passes the birds (all birds share the same X).
        foreach (var pipe in _pipes.Where(p => !p.Passed && p.Right < BirdX - BirdRadius))
        {
            pipe.Passed = true;
            foreach (var bird in living.Where(b => b.IsAlive)) bird.Score++;
        }
    }

    /// <summary>The first pipe the birds haven't got past yet. This is what the AI should look at.</summary>
    public Pipe NextPipe() => _pipes.First(p => p.Right > BirdX - BirdRadius);

    private void SpawnPipe(float x)
    {
        float min = GapMargin + GapSize / 2;
        float max = Height - GapMargin - GapSize / 2;
        _pipes.Add(new Pipe(++_pipesSpawned, x, min + (float)_random.NextDouble() * (max - min)));
    }
}
