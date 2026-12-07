// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

using FlappyBird.Ai;
using FlappyBird.Game;
using FlappyBird.Rendering;
using Raylib_cs;

Raylib.InitWindow(World.Width, World.Height, "Training Flappy Bird");
Raylib.SetTargetFPS(60);

var world = new World();
var population = new Population(100);

while (!Raylib.WindowShouldClose())
{
    // 1. One frame of the game: every living bird asks its brain whether to flap
    population.Step(world, World.FixedDt);

    // 2. Generation over (all dead, or someone hit the pipe limit)? Breed the next one and reset the pipes
    if (population.GenerationOver())
    {
        population.NextGeneration();
        world.Reset();
    }

    // 3. Draw: pipe numbers show the score; bars show the training stats
    Raylib.BeginDrawing();
    Renderer.Draw(world, population.Birds, new Hud(
        TopLeft:     $"Generation {population.Generation}",
        TopRight:    $"Alive {population.AliveCount} / {population.Size}",
        BottomLeft:  $"Training cap {population.PipeLimit}",
        BottomRight: $"Best {population.BestScore}",
        Progress:    (float)population.CurrentScore / population.PipeLimit));
    Raylib.EndDrawing();
}

Raylib.CloseWindow();
