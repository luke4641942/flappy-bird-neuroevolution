# Training Flappy Bird

A population of 100 birds teaches itself to play a flappy-bird-style game by **evolving neural networks**. There are no ML libraries: each bird's brain runs on the autograd engine and `Mlp` I built from scratch in C# in [Learning Micrograd](../Learning%20Micrograd/).

<!-- VIDEOS: record each clip (Cmd+Shift+5 on macOS), convert to GIF, and save to docs/images/.
     GIFs stored in the repo autoplay on GitHub. To use .mp4 instead: drag the file into the README
     editor on github.com, then paste the https://github.com/user-attachments/... link it gives you into src. -->
<table>
  <tr>
    <th>Generation 1: random brains</th>
    <th>After ~30 minutes of training</th>
  </tr>
  <tr>
    <td><img src="docs/images/training_start.gif" alt="Generation 1: birds with random brains crash almost immediately" width="400"></td>
    <td><img src="docs/images/training_end.gif" alt="After training: birds fly through pipe after pipe" width="400"></td>
  </tr>
</table>

> **About the clips:** the right-hand clip was recorded after about **30 minutes** of training in real time, at generation 12, with birds past pipe 338 and the training cap risen from 100 to 400. Nothing is optimised: every bird's brain runs on my hand-written scalar autograd engine (one object per number, no tensors, no GPU), the game runs at normal speed with no fast-forward, and the evolution settings haven't been tuned. A tensor library or headless fast-forward would train in a fraction of the time.

## How it works

### The brain
Each bird has a small neural network: **4 inputs → 6 hidden neurons → 1 output** (`tanh` activations, 37 weights and biases). Every frame it sees:

| Input | Scaled by |
|---|---|
| Height of the bird | screen height |
| Vertical speed | max fall speed |
| Horizontal distance to the next pipe | screen width |
| Height of the gap relative to the bird | screen height |

All four are scaled to roughly -1 to 1 so no single input swamps the others. The output is between -1 and 1: **above 0 means flap.**

### Evolution instead of backprop
Backprop needs a correct answer for every output, and this game doesn't have one per frame. The only feedback is "you crashed 3 seconds later". Evolution needs nothing but a score:

1. **Play:** all 100 birds fly at once until they crash.
2. **Score:** fitness is how long each bird survived.
3. **Select:** the top 10% are carried into the next generation unchanged (*elitism*), so the best brain found so far is never lost.
4. **Mutate:** the other 90 are copies of random elites, with about 10% of their weights nudged by up to ±0.5. Most mutations make a bird worse, and occasionally one makes it better; that bird becomes a parent next time.
5. **Repeat.**

### Training cap
A trained bird can fly forever, which would freeze evolution. So a generation also ends when a bird reaches a **training cap** of pipes. The cap starts at 100 and doubles (200, 400, 800…, up to a maximum of 10,000) whenever 10 or more birds survive to it. The challenge grows as the birds improve, which is a simple form of *curriculum learning*.

## One million pipes

<p align="center">
  <img src="docs/images/one_million.gif" alt="Victory lap: the saved brain's bird crossing pipe 1,000,000" width="480">
</p>

The saved champion brain took **27 generations** of training and was only ever trained up to the **10,000-pipe** training cap. In the victory lap (one bird, no cap, on a random course it had never seen) it flew past **1,000,000 pipes**, 100× further than it was trained for. A pipe passes every 1.5 seconds of game time, so that's over **17 days of non-stop flying without a single mistake**. The run was fast-forwarded with the speed keys, then slowed to 1x to record the crossing.

## Results

In a headless test run, with no window and the run cut off at 2 minutes:

| Generation | Best bird survived |
|---|---|
| 0 (random) | 3.7 s |
| 10 | 15.7 s |
| 13 | 42.7 s |
| 14 onwards | full 2 minutes, every generation |

<!-- TODO: replace with numbers from your own run, or a chart of best score per generation -->

## What's on screen
- **Top bar:** generation and birds still alive.
- **Pipes:** each pipe shows its number, which fades once passed, so the score can be read off the screen.
- **Bottom bar:** the current training cap, the best score so far, and a progress bar towards the cap.

## Design decisions
- **The game logic has no drawing code.** `World` can run without a window, so training can be tested and sped up headlessly.
- **Fixed time step:** every frame advances 1/60 s regardless of real frame rate, so a given brain always behaves identically.
- **One game for any number of players:** `World.Update` takes a list of birds, so the same code runs a human player or 100 AIs.
- **Seedable pipe layouts:** `new World(seed)` replays the same course, for comparing generations fairly.

## Who wrote what
This is a learning project, so I want to be clear about the split:
- **Me:** the neural network engine ([Learning Micrograd](../Learning%20Micrograd/)), the bird's brain (`Ai/Brain.cs`), and the genetic algorithm (`Ai/Population.cs`).
- **Written with Claude (AI assistant):** the game itself, the rendering, and the training cap and HUD helpers. Files and sections are marked `CLAUDE WRITTEN` / `Claude added` in the code.

## Run

Requires the .NET 10 SDK. From the repo root:

```sh
# Train: press 1-4 to change speed (1x, 10x, 100x, MAX). Every new record is saved to best_brain.json
dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird"

# Victory lap: one bird flies with the saved best brain and no cap. Press R for a new course
dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird" -- victory
```

## Project layout

```
src/FlappyBird/
├── Game/        Bird, Pipe, World: rules and physics, no drawing
├── Ai/          Brain (wraps Mlp) and Population (the genetic algorithm)
├── Rendering/   Raylib drawing and HUD
└── Program.cs   Game loop: step → evolve when the generation ends → draw
```

## Roadmap

- [x] Playable game
- [x] Neural network brain
- [x] Evolution: fitness, elitism, mutation
- [x] Training cap that rises as birds improve
- [x] Speed keys (1x / 10x / 100x / MAX) to train faster than real time
- [x] Save the best brain to a file, plus a victory lap mode that loads and plays it
- [ ] Chart of best score per generation
- [ ] Compare against reinforcement learning (backprop-based) on the same game
