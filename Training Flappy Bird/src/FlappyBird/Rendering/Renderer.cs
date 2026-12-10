// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

using FlappyBird.Game;
using Raylib_cs;

namespace FlappyBird.Rendering;

/// <summary>
/// The text shown in the top and bottom bars. Progress (0..1) fills a bar in the bottom middle; null hides it.
/// Kept as plain strings so the Renderer doesn't need to know about Population.
/// </summary>
public record Hud(string TopLeft, string TopRight, string BottomLeft, string BottomRight, float? Progress = null);

/// <summary>
/// Draws the world with Raylib. Kept separate from Game/ so the game can run without a window.
/// </summary>
public static class Renderer
{
    private static readonly Color Sky = new(135, 206, 235, 255);
    private static readonly Color PipeGreen = new(60, 170, 70, 255);
    private static readonly Color PipeEdge = new(30, 100, 40, 255);
    private static readonly Color BirdColor = new(255, 160, 40, 200); // slightly see-through so overlapping AI birds are visible
    private static readonly Color BarBackground = new(0, 0, 0, 140);
    private static readonly Color ProgressFill = new(255, 200, 60, 255);
    private static readonly Color PassedNumber = new(255, 255, 255, 110);

    private const int BarHeight = 40;
    private const int HudFontSize = 24;
    private const int PipeNumberFontSize = 28;
    private const int Padding = 15;

    /// <summary>underPipes (optional) draws on the sky before the pipes, e.g. the decision map.</summary>
    public static void Draw(World world, IEnumerable<Bird> birds, Hud hud, Action? underPipes = null)
    {
        Raylib.ClearBackground(Sky);
        underPipes?.Invoke();

        foreach (var pipe in world.Pipes)
            DrawPipe(pipe);

        foreach (var bird in birds.Where(b => b.IsAlive))
        {
            Raylib.DrawCircle((int)World.BirdX, (int)bird.Y, World.BirdRadius, BirdColor);
            Raylib.DrawCircle((int)World.BirdX + 6, (int)bird.Y - 5, 4, Color.White); // eye
            Raylib.DrawCircle((int)World.BirdX + 7, (int)bird.Y - 5, 2, Color.Black);
        }

        DrawBars(hud);
    }


    private static void DrawPipe(Pipe pipe)
    {
        int x = (int)pipe.X, w = (int)World.PipeWidth;
        int gapTop = (int)pipe.GapTop, gapBottom = (int)pipe.GapBottom;

        DrawPipeRect(x, 0, w, gapTop);
        DrawPipeRect(x, gapBottom, w, World.Height - gapBottom);

        // The pipe's number, just below the gap on the bottom pipe. Faded once the birds are past it.
        string label = Commas(pipe.Number);
        int textX = x + (w - Raylib.MeasureText(label, PipeNumberFontSize)) / 2;
        Raylib.DrawText(label, textX, gapBottom + 10, PipeNumberFontSize, pipe.Passed ? PassedNumber : Color.White);
    }

    private static void DrawPipeRect(int x, int y, int w, int h)
    {
        Raylib.DrawRectangle(x, y, w, h, PipeGreen);
        Raylib.DrawRectangleLines(x, y, w, h, PipeEdge);
    }

    /// <summary>A dimmed screen with a centred box: a big title, then smaller lines of text.</summary>
    public static void DrawBanner(string title, params string[] lines)
    {
        const int titleSize = 44, lineSize = 22, lineGap = 34, boxPadding = 30;
        int boxWidth = Math.Max(Raylib.MeasureText(title, titleSize),
                                lines.Length == 0 ? 0 : lines.Max(l => Raylib.MeasureText(l, lineSize))) + boxPadding * 2;
        int boxHeight = titleSize + 20 + lines.Length * lineGap + boxPadding * 2;
        int bx = (World.Width - boxWidth) / 2, by = (World.Height - boxHeight) / 2;

        Raylib.DrawRectangle(0, 0, World.Width, World.Height, new Color(0, 0, 0, 150));
        Raylib.DrawRectangle(bx, by, boxWidth, boxHeight, new Color(25, 35, 45, 235));
        Raylib.DrawRectangleLines(bx, by, boxWidth, boxHeight, ProgressFill);

        Raylib.DrawText(title, (World.Width - Raylib.MeasureText(title, titleSize)) / 2, by + boxPadding, titleSize, ProgressFill);
        for (int i = 0; i < lines.Length; i++)
            Raylib.DrawText(lines[i], (World.Width - Raylib.MeasureText(lines[i], lineSize)) / 2,
                            by + boxPadding + titleSize + 20 + i * lineGap, lineSize, Color.White);
    }

    private static void DrawBars(Hud hud)
    {
        int textOffset = (BarHeight - HudFontSize) / 2;
        int bottomY = World.Height - BarHeight;

        // Top bar
        Raylib.DrawRectangle(0, 0, World.Width, BarHeight, BarBackground);
        Raylib.DrawText(hud.TopLeft, Padding, textOffset, HudFontSize, Color.White);
        DrawTextRight(hud.TopRight, textOffset);

        // Bottom bar
        Raylib.DrawRectangle(0, bottomY, World.Width, BarHeight, BarBackground);
        Raylib.DrawText(hud.BottomLeft, Padding, bottomY + textOffset, HudFontSize, Color.White);
        DrawTextRight(hud.BottomRight, bottomY + textOffset);

        if (hud.Progress is float progress)
        {
            const int barWidth = 220, barHeight = 14;
            int bx = (World.Width - barWidth) / 2;
            int by = bottomY + (BarHeight - barHeight) / 2;
            Raylib.DrawRectangle(bx, by, barWidth, barHeight, new Color(255, 255, 255, 60));
            Raylib.DrawRectangle(bx, by, (int)(barWidth * Math.Clamp(progress, 0f, 1f)), barHeight, ProgressFill);
            Raylib.DrawRectangleLines(bx, by, barWidth, barHeight, Color.White);
        }
    }

    /// <summary>1000000 -> "1,000,000". Invariant culture, so it's commas on every computer.</summary>
    public static string Commas(int n) => n.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);

    private static void DrawTextRight(string text, int y) =>
        Raylib.DrawText(text, World.Width - Padding - Raylib.MeasureText(text, HudFontSize), y, HudFontSize, Color.White);
}
