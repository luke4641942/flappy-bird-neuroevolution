namespace FlappyBird.Game;

/// <summary>
/// One bird: where it is, how fast it's falling, and whether it's still alive.
/// Knows nothing about neural networks: a human or an AI can both control it via Flap().
/// </summary>
public class Bird
{
    // TODO: properties: Y (height on screen), Velocity (positive = falling), IsAlive, Score (frames survived or pipes passed)

    // TODO: Flap(): set Velocity to an upward kick (e.g. World.FlapStrength)

    // TODO: Update(float dt): apply gravity to Velocity, then Velocity to Y
}
