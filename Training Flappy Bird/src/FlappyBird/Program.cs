// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

using FlappyBird.Game;
using FlappyBird.Rendering;
using Raylib_cs;

Raylib.InitWindow(World.Width, World.Height, "Training Flappy Bird");
Raylib.SetTargetFPS(60);

// ---- Human play mode: Space/click to flap, R to restart ----
// Later (Stage 2/3) this becomes: population.Step(world, World.FixedDt); if all dead -> next generation.
var world = new World();
var bird = new Bird();

while (!Raylib.WindowShouldClose())
{
    if (Raylib.IsKeyPressed(KeyboardKey.Space) || Raylib.IsMouseButtonPressed(MouseButton.Left))
        bird.Flap();

    if (!bird.IsAlive && Raylib.IsKeyPressed(KeyboardKey.R))
    {
        world.Reset();
        bird = new Bird();
    }

    world.Update(World.FixedDt, [bird]);

    Raylib.BeginDrawing();
    if (bird.IsAlive)
        Renderer.Draw(world, [bird], $"Score: {bird.Score}");
    else
        Renderer.Draw(world, [bird], $"Score: {bird.Score}", "Game over - press R to restart");
    Raylib.EndDrawing();
}

Raylib.CloseWindow();
