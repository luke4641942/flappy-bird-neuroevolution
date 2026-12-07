// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

using FlappyBird.Game;
using Raylib_cs;

namespace FlappyBird.Rendering;

/// <summary>
/// Draws the world with Raylib. Kept separate from Game/ so the game can run without a window.
/// </summary>
public static class Renderer
{
    private static readonly Color Sky = new(135, 206, 235, 255);
    private static readonly Color PipeGreen = new(60, 170, 70, 255);
    private static readonly Color PipeEdge = new(30, 100, 40, 255);
    private static readonly Color BirdColor = new(255, 160, 40, 200); // slightly see-through so overlapping AI birds are visible

    /// <param name="hud">Lines of text to show top-left, e.g. score, or generation/alive/best for the AI.</param>
    public static void Draw(World world, IEnumerable<Bird> birds, params string[] hud)
    {
        Raylib.ClearBackground(Sky);

        foreach (var pipe in world.Pipes)
        {
            int x = (int)pipe.X, w = (int)World.PipeWidth;
            DrawPipe(x, 0, w, (int)pipe.GapTop);
            DrawPipe(x, (int)pipe.GapBottom, w, World.Height - (int)pipe.GapBottom);
        }

        foreach (var bird in birds.Where(b => b.IsAlive))
        {
            Raylib.DrawCircle((int)World.BirdX, (int)bird.Y, World.BirdRadius, BirdColor);
            Raylib.DrawCircle((int)World.BirdX + 6, (int)bird.Y - 5, 4, Color.White); // eye
            Raylib.DrawCircle((int)World.BirdX + 7, (int)bird.Y - 5, 2, Color.Black);
        }

        for (int i = 0; i < hud.Length; i++)
            Raylib.DrawText(hud[i], 15, 15 + i * 30, 26, Color.Black);
    }

    private static void DrawPipe(int x, int y, int w, int h)
    {
        Raylib.DrawRectangle(x, y, w, h, PipeGreen);
        Raylib.DrawRectangleLines(x, y, w, h, PipeEdge);
    }
}
