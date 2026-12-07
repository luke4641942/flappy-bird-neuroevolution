using Raylib_cs;

namespace FlappyBird.Rendering;

/// <summary>
/// Draws the world with Raylib. Kept separate from Game/ so the game can run without a window.
/// </summary>
public static class Renderer
{
    // TODO: Draw(World world, IEnumerable<Bird> birds, Population? population):
    //   sky background, pipes as rectangles, each live bird as a circle,
    //   and a HUD with generation, birds alive and best score (Raylib.DrawText)

    public static void DrawPlaceholder()
    {
        Raylib.ClearBackground(new Color(135, 206, 235, 255));
        Raylib.DrawCircle(150, 300, 15, Color.Orange);
        Raylib.DrawText("Raylib works! Now build Game/", 20, 20, 24, Color.Black);
    }
}
