// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

using FlappyBird;
using FlappyBird.Ai;
using FlappyBird.Game;
using FlappyBird.Rendering;
using Raylib_cs;

// Three ways to run:
//   dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird"                     -> train (saves latest_brain.json)
//   dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird" -- victory          -> victory lap: the fully trained champion
//   dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird" -- victory latest   -> victory lap: your latest training run
bool victoryLap = args.Contains("victory");
bool useLatest = args.Contains("latest");
string brainPath = useLatest ? BrainFile.LatestPath : BrainFile.ChampionPath;

if (victoryLap && !File.Exists(brainPath))
{
    Console.WriteLine(useLatest
        ? $"No training run saved yet at {brainPath}. Train first (run without 'victory')."
        : $"Champion brain missing at {brainPath}. Restore it with git, or train and use 'victory latest'.");
    return;
}

// The victory lap has a brain panel on the right; training doesn't (100 brains don't fit in one panel)
Raylib.InitWindow(victoryLap ? World.Width + BrainView.PanelWidth : World.Width, World.Height, victoryLap ? "Victory Lap" : "Training Flappy Bird");
Raylib.SetTargetFPS(60);

bool showMap = true; // victory lap: M toggles the decision map (green sky where the brain would flap)

if (victoryLap) RunVictoryLap();
else RunTraining();

Raylib.CloseWindow();


void RunTraining()
{
    var world = new World();
    var population = new Population(100);
    var speed = new SpeedControl();
    string path = BrainFile.LatestPath; // never the champion: that one stays as committed
    int savedScore = -1;                // this run's record so far; the first generation always saves
    string lastSave = "Nothing saved yet this run";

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
                    lastSave = $"Saved brain: {Renderer.Commas(savedScore)} pipes (gen {population.BestBrainGeneration})";
                    Console.WriteLine($"New best brain saved: {Renderer.Commas(savedScore)} pipes, generation {population.BestBrainGeneration} -> {path}");
                }
            }
        });

        // 4. Draw: pipe numbers show the score; bars show the training stats
        Raylib.BeginDrawing();
        Renderer.Draw(world, population.Birds, new Hud(
            TopLeft:     $"Generation {population.Generation}   Speed {speed.Label}  [1-4]",
            TopRight:    $"Alive {population.AliveCount} / {population.Size}",
            BottomLeft:  $"Training cap {Renderer.Commas(population.PipeLimit)}",
            BottomRight: lastSave,
            Progress:    (float)population.CurrentScore / population.PipeLimit));

        // 5. Solved: 10+ birds reached the maximum cap, so training has stopped
        if (population.TrainingComplete)
            Renderer.DrawBanner("TRAINING COMPLETE",
                $"10+ birds flew all {Renderer.Commas(population.PipeLimit)} pipes in generation {population.Generation - 1}",
                lastSave,
                "Close this window, then fly the bird you just trained:",
                "dotnet run -c Release --project \"Training Flappy Bird/src/FlappyBird\" -- victory latest");
        Raylib.EndDrawing();
    }
}


void RunVictoryLap()
{
    var (brain, info) = BrainFile.Load(brainPath);
    string who = useLatest ? "Latest training" : "Champion";
    var world = new World();
    var bird = new Bird();
    var speed = new SpeedControl();
    double[][]? decision = null;  // the brain's activations at its last decision (what the panel shows)
    float decisionVelocity = 0;   // the bird's speed at that moment (what the decision map uses)
    float flapGlow = 0;           // 1 right after a flap, fading to 0: keeps FLAP! visible on screen

    while (!Raylib.WindowShouldClose())
    {
        if (Raylib.IsKeyPressed(KeyboardKey.M)) showMap = !showMap;
        // R = new run on a fresh random course
        if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            world.Reset();
            bird = new Bird();
        }

        // One bird, no training cap: it flies until it crashes (or forever)
        flapGlow = Math.Max(0, flapGlow - Raylib.GetFrameTime() * 4); // fades out over 0.25 s
        speed.RunFrame(() =>
        {
            if (!bird.IsAlive) return;
            // Capture the decision BEFORE the bird moves, so the panel shows what the brain saw when it chose
            decision = BrainView.Decide(brain, bird, world);
            decisionVelocity = bird.Velocity;
            if (brain.ShouldFlap(bird, world))
            {
                bird.Flap();
                flapGlow = 1;
            }
            world.Update(World.FixedDt, [bird]);
        });

        Raylib.BeginDrawing();
        Renderer.Draw(world, [bird], new Hud(
            TopLeft:     $"Victory lap   Speed {speed.Label}  [1-4]",
            TopRight:    $"{who}: gen {info.Generation}, trained to {Renderer.Commas(info.Score)}",
            BottomLeft:  bird.IsAlive ? $"Score {Renderer.Commas(bird.Score)}" : $"Crashed at {Renderer.Commas(bird.Score)}!",
            BottomRight: "R = new run"),
            underPipes: showMap ? () => BrainView.DrawDecisionMap(brain, decisionVelocity, world) : null);
        BrainView.DrawPanel(brain.Mlp, decision, flapGlow, $"{who} brain", $"generation {info.Generation}", showMap);
        Raylib.EndDrawing();
    }
}
