// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

using FlappyBird;
using FlappyBird.Ai;
using FlappyBird.Game;
using FlappyBird.Rendering;
using Raylib_cs;

// Two modes:
//   dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird"              -> train (saves best_brain.json)
//   dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird" -- victory   -> victory lap with the saved brain
bool victoryLap = args.Contains("victory");

if (victoryLap && !File.Exists(BrainFile.DefaultPath))
{
    Console.WriteLine($"No saved brain yet at {BrainFile.DefaultPath}. Train first (run without 'victory').");
    return;
}

Raylib.InitWindow(World.Width, World.Height, victoryLap ? "Victory Lap" : "Training Flappy Bird");
Raylib.SetTargetFPS(60);

if (victoryLap) RunVictoryLap();
else RunTraining();

Raylib.CloseWindow();


void RunTraining()
{
    var world = new World();
    var population = new Population(100);
    var speed = new SpeedControl();
    string path = BrainFile.DefaultPath;
    int savedScore = BrainFile.SavedScore(path); // only overwrite the file when we beat what's already saved
    string lastSave = savedScore >= 0 ? $"Saved record {savedScore}" : "No brain saved yet";

    while (!Raylib.WindowShouldClose())
    {
        if (!population.TrainingComplete) speed.RunFrame(() =>
        {
            if (population.TrainingComplete) return; // finished partway through a fast frame: stop stepping

            // 1. One step of the game: every living bird asks its brain whether to flap
            population.Step(world, World.FixedDt);

            // 2. Generation over (all dead, or someone hit the pipe limit)? Breed the next one and reset the pipes
            if (population.GenerationOver())
            {
                population.NextGeneration();
                world.Reset();

                // 3. New all-time record? Save that brain to disk
                if (population.BestBrain is not null && population.BestScore > savedScore)
                {
                    savedScore = (int)population.BestScore;
                    BrainFile.Save(population.BestBrain, savedScore, population.BestBrainGeneration, path);
                    lastSave = $"Saved brain: {savedScore} pipes (gen {population.BestBrainGeneration})";
                    Console.WriteLine($"New best brain saved: {savedScore} pipes, generation {population.BestBrainGeneration} -> {path}");
                }
            }
        });

        // 4. Draw: pipe numbers show the score; bars show the training stats
        Raylib.BeginDrawing();
        Renderer.Draw(world, population.Birds, new Hud(
            TopLeft:     $"Generation {population.Generation}   Speed {speed.Label}  [1-4]",
            TopRight:    $"Alive {population.AliveCount} / {population.Size}",
            BottomLeft:  $"Training cap {population.PipeLimit}",
            BottomRight: lastSave,
            Progress:    (float)population.CurrentScore / population.PipeLimit));

        // 5. Solved: 10+ birds reached the maximum cap, so training has stopped
        if (population.TrainingComplete)
            Renderer.DrawBanner("TRAINING COMPLETE",
                $"10+ birds flew all {population.PipeLimit:N0} pipes in generation {population.Generation - 1}",
                lastSave,
                "Close this window, then run the victory lap:",
                "dotnet run -c Release --project \"Training Flappy Bird/src/FlappyBird\" -- victory");
        Raylib.EndDrawing();
    }
}


void RunVictoryLap()
{
    var (brain, info) = BrainFile.Load(BrainFile.DefaultPath);
    var world = new World();
    var bird = new Bird();
    var speed = new SpeedControl();

    while (!Raylib.WindowShouldClose())
    {
        // R = new run on a fresh random course
        if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            world.Reset();
            bird = new Bird();
        }

        // One bird, no training cap: it flies until it crashes (or forever)
        speed.RunFrame(() =>
        {
            if (!bird.IsAlive) return;
            if (brain.ShouldFlap(bird, world)) bird.Flap();
            world.Update(World.FixedDt, [bird]);
        });

        Raylib.BeginDrawing();
        Renderer.Draw(world, [bird], new Hud(
            TopLeft:     $"Victory lap   Speed {speed.Label}  [1-4]",
            TopRight:    $"Brain: gen {info.Generation}, trained to {info.Score}",
            BottomLeft:  bird.IsAlive ? $"Score {bird.Score}" : $"Crashed at {bird.Score}!",
            BottomRight: "R = new run"));
        Raylib.EndDrawing();
    }
}
