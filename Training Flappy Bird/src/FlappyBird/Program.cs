using FlappyBird.Game;
using FlappyBird.Rendering;
using Raylib_cs;

Raylib.InitWindow(World.Width, World.Height, "Training Flappy Bird");
Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    float dt = Raylib.GetFrameTime();

    // Stage 1 (playable game): if Space is pressed, bird.Flap(); world.Update(dt, [bird])
    // Stage 2 (AI): population.Step(world, dt); if population.AllDead() -> population.NextGeneration(); world.Reset()

    Raylib.BeginDrawing();
    Renderer.DrawPlaceholder(); // later: Renderer.Draw(world, birds, population)
    Raylib.EndDrawing();
}

Raylib.CloseWindow();
