namespace FlappyBird.Game;

/// <summary>
/// The game rules: constants, the pipes, spawning, and collisions.
/// Deliberately has no drawing code so training can run "headless" (no window) at full speed.
/// </summary>
public class World
{
    // Tweak these until the game feels right when you play it yourself.
    public const int Width = 800;
    public const int Height = 600;
    public const float Gravity = 1500f;      // pixels per second²
    public const float FlapStrength = -450f; // upward velocity after a flap
    public const float PipeSpeed = 200f;     // pixels per second
    public const float PipeWidth = 70f;
    public const float GapSize = 160f;
    public const float PipeSpacing = 300f;   // horizontal distance between pipes
    public const float BirdX = 150f;         // birds stay still horizontally; the pipes move
    public const float BirdRadius = 15f;

    // TODO: List<Pipe> Pipes
    // TODO: Update(float dt, IEnumerable<Bird> birds): move pipes, spawn new ones, remove off-screen ones,
    //       update each bird, kill birds that hit a pipe or leave the screen, add score
    // TODO: NextPipe(): the first pipe whose right edge is still ahead of the bird (the AI needs this for its inputs)
    // TODO: Reset()
}
