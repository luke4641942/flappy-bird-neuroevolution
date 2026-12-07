// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

namespace FlappyBird.Game;

/// <summary>
/// One bird: where it is, how fast it's falling, and whether it's still alive.
/// Knows nothing about neural networks: a human or an AI can both control it via Flap().
/// Birds never move sideways; the pipes scroll towards them at World.BirdX.
/// </summary>
public class Bird
{
    public float Y { get; private set; } = World.Height / 2f; // centre of the bird, 0 = top of screen
    public float Velocity { get; private set; }               // pixels per second, positive = falling
    public bool IsAlive { get; private set; } = true;
    public int Score { get; internal set; }                   // pipes passed
    public float TimeAlive { get; private set; }              // seconds survived: a smooth fitness signal for the AI

    public void Flap()
    {
        if (IsAlive) Velocity = World.FlapStrength;
    }

    public void Update(float dt)
    {
        if (!IsAlive) return;
        Velocity = Math.Min(Velocity + World.Gravity * dt, World.MaxFallSpeed);
        Y += Velocity * dt;
        TimeAlive += dt;
    }

    public void Kill() => IsAlive = false;
}
