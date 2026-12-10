# Training Flappy Bird

A population of 100 birds teaches itself to play a flappy-bird-style game by **evolving neural networks**. There are no ML libraries: each bird's brain runs on the autograd engine and `Mlp` I built from scratch in C# in [Learning Micrograd](../Learning%20Micrograd/).

## One million pipes

<!-- VIDEO: one_million_brain.gif = the victory lap past pipe 1,000,000 with the brain panel and decision map showing -->
<p align="center">
  <img src="docs/images/one_million_brain.gif" alt="Victory lap: the champion bird flying past pipe 1,000,000, with its neural network firing live beside the game and the sky tinted green where it would flap" width="720">
</p>

The saved champion brain took **27 generations** of training and was only ever trained up to the **10,000-pipe** training cap. In the victory lap (one bird, no cap, on a random course it had never seen) it flew past **1,000,000 pipes**, 100× further than it was trained for. A pipe passes every 1.5 seconds of game time, so that's over **17 days of non-stop flying without a single mistake**. The run was fast-forwarded with the speed keys, then slowed to 1x to record it past the million mark.

**On the right is its brain, live:** the 4 inputs feed 6 hidden neurons, which feed the flap neuron, and each neuron lights up as it fires. The **green sky** marks everywhere this brain would flap if the bird were there. It forms a clean band just below each gap: the rule it learned, worked out from 4 numbers with no memory of the course.

## Training: from random brains to skilled flyers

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

![The champion brain's network beside the game, with the sky tinted where it flaps](docs/images/brain_panel.png)

- **Victory lap: brain panel (right):** the champion's network, live: 4 inputs → 6 hidden neurons → flap. Lines are blue for positive weights and red for negative, and thicker means stronger. Neurons glow orange when firing positive and blue when negative, and the output shows **FLAP!** whenever the bird flaps.
- **Victory lap: decision map (green sky):** every patch of sky where the champion *would* flap if the bird were there, at its current speed. It flaps in a clean band below each gap. Press **M** to toggle it.
- **Top bar:** generation and birds still alive.
- **Pipes:** each pipe shows its number, which fades once passed, so the score can be read off the screen.
- **Bottom bar:** the current training cap, the best score so far, and a progress bar towards the cap.

### Does the green map mean the bird has memorised the course?

No. The map shows green around pipes the bird hasn't reached yet, but the brain knows nothing about those pipes. Each frame, two separate things happen:

1. **The real bird's decision: one call.** `Brain.ShouldFlap` asks the world for the *next* pipe only, builds the 4 inputs from it (height, speed, distance to that pipe, gap above or below), and runs the network once. That gives one yes/no, and it's all the bird ever uses.
2. **The green map: about 4,800 calls, for drawing only.** `BrainView.DrawDecisionMap` is drawing code, and it can see every pipe in the world. For each 10×10 patch of sky it makes up a pretend bird at that spot. It builds that bird's 4 inputs from the first pipe to the right of the patch, asks the same brain "would you flap?", and colours the patch green if the answer is yes.

So near pipe 38, the *map code* works out "distance to pipe 38" and "pipe 38's gap is above or below you" and hands those numbers to the brain. The brain just answers the question it's given. The map is the brain's answers to thousands of made-up situations, drawn where they'd happen.

The brain also can't memorise anything:
- It's a plain feed-forward network. It gets 4 numbers, gives a yes/no, and keeps nothing for the next frame.
- It never sees the course or which pipe number it's on.
- Every victory lap is a new random course, and the 1,000,000-pipe run was on a course it had never seen.

**What the staircase shape does show:** the rule it learned. Approaching a pipe, the green edge rises: far from the pipe it lets itself sink lower before flapping, and close to the pipe it flaps earlier to line up with the gap. Just past a pipe, the edge jumps to match the next gap. The map uses the bird's *current* speed for every patch, so the shape also shifts as the bird rises and falls.

## Design decisions
- **The game logic has no drawing code.** `World` can run without a window, so training can be tested and sped up headlessly.
- **Fixed time step:** every frame advances 1/60 s regardless of real frame rate, so a given brain always behaves identically.
- **One game for any number of players:** `World.Update` takes a list of birds, so the same code runs a human player or 100 AIs.
- **Seedable pipe layouts:** `new World(seed)` replays the same course, for comparing generations fairly.

## Who wrote what
This is a learning project, so I want to be clear about the split:
- **Me:** the neural network engine ([Learning Micrograd](../Learning%20Micrograd/)), the bird's brain (`Ai/Brain.cs`), and the genetic algorithm (`Ai/Population.cs`).
- **Written with Claude (AI assistant):** the game itself, the rendering, and the training cap, HUD, brain panel and decision map. Files and sections are marked `CLAUDE WRITTEN` / `Claude added` in the code.

## Run

Requires the .NET 10 SDK. From the repo root:

**Watch the fully trained bird.** This is the champion that flew 1,000,000+ pipes (`champion_brain.json`, 27 generations). One bird, no cap, with the brain panel and decision map:

```sh
dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird" -- victory
```

**Train your own.** 100 birds start from random brains. The best brain of your run is saved to `latest_brain.json` every time it sets a new record. Each new run starts fresh, and the champion is never overwritten:

```sh
dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird"
```

**Fly the bird you trained.** The same victory lap, using the brain from your latest training run:

```sh
dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird" -- victory latest
```

> **Tip: press 1-4 to speed up.** 1 = 1x, 2 = 10x, 3 = 100x, 4 = MAX (as fast as your machine allows). This works in both modes. Training at 1x takes a long time, so use 3 or 4 and drop back to 1 to watch. The game logic runs on a fixed time step, so a brain behaves exactly the same at any speed.

| Key | Training | Victory lap |
|---|---|---|
| 1-4 | Speed: 1x / 10x / 100x / MAX | Speed: 1x / 10x / 100x / MAX |
| M | | Toggle the decision map |
| R | | New run on a fresh course |

## Project layout

```
src/FlappyBird/
├── Game/                 Bird, Pipe, World: rules and physics, no drawing
├── Ai/                   Brain (wraps Mlp), Population (the genetic algorithm), BrainFile (save/load)
├── Rendering/            Raylib drawing, HUD, BrainView (brain panel + decision map)
├── SpeedControl.cs       The 1-4 speed keys
├── Program.cs            Training and victory lap loops
├── champion_brain.json   The fully trained bird (committed; training never overwrites it)
└── latest_brain.json     Your own latest training run (created when you train; git-ignored)
```

## Roadmap

- [x] Playable game
- [x] Neural network brain
- [x] Evolution: fitness, elitism, mutation
- [x] Training cap that rises as birds improve
- [x] Speed keys (1x / 10x / 100x / MAX) to train faster than real time
- [x] Save the best brain to a file, plus a victory lap mode for the committed champion or your own latest run
- [x] Live brain panel and decision map (victory lap)
- [ ] Chart of best score per generation
- [ ] Compare against reinforcement learning (backprop-based) on the same game
