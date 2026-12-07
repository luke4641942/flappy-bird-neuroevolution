// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

namespace FlappyBird.Game;

/// <summary>
/// One pair of pipes (top and bottom) with a gap the bird has to fly through.
/// </summary>
public class Pipe(int number, float x, float gapY)
{
    public int Number { get; } = number;           // 1st pipe of the run = 1, next = 2, ... (shown on screen)
    public float X { get; private set; } = x;      // left edge
    public float GapY { get; } = gapY;             // centre of the gap
    public bool Passed { get; set; }               // already counted towards the score?

    public float Right => X + World.PipeWidth;
    public float GapTop => GapY - World.GapSize / 2;
    public float GapBottom => GapY + World.GapSize / 2;

    public void Update(float dt) => X -= World.PipeSpeed * dt;

    /// <summary>True if the bird (a circle) overlaps the top or bottom pipe (rectangles).</summary>
    public bool Hits(Bird bird)
    {
        float r = World.BirdRadius;
        bool overlapsHorizontally = World.BirdX + r > X && World.BirdX - r < Right;
        bool outsideGap = bird.Y - r < GapTop || bird.Y + r > GapBottom;
        return overlapsHorizontally && outsideGap;
    }
}
