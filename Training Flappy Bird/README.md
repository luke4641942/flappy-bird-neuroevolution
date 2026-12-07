# Training Flappy Bird

Teaching neural networks to play a flappy-bird-style game, using the `Value` / `Mlp` engine built in [Learning Micrograd](../Learning%20Micrograd/).

## Approach: neuroevolution

Instead of backprop, birds learn by **evolution**:

1. Spawn a population of birds (e.g. 100), each with a randomly initialised `Mlp` brain.
2. Every frame, each brain sees a few numbers (its height, its velocity, the distance to the next pipe, where the gap is) and outputs "flap" or "don't flap".
3. When every bird has crashed, score each one by how far it got (its **fitness**).
4. Keep the best few, copy them, and randomly nudge (**mutate**) the copies' weights to make the next generation.
5. Repeat. Within a few dozen generations the birds play well.

Why not backprop? Backprop needs a "correct answer" for every output. Here there isn't one per frame, only "you died 3 seconds later". Evolution only needs a score. (Reinforcement learning is the backprop-based way to handle that, which is a good follow-up project.)

## Tasks

- [ ] **Stage 1: playable game.** `Game/` (Bird, Pipe, World) plus `Rendering/Renderer.cs`. Play it with Space.
- [ ] **Stage 2: one brain.** `Ai/Brain.cs`. Hook a random `Mlp` up to a bird and watch it flap badly.
- [ ] **Stage 3: evolution.** `Ai/Population.cs`. Many birds, fitness, selection, mutation, generations.
- [ ] **Stage 4: speed and polish.** Fast-forward / headless training, save the best brain, plot best score per generation.

## Run

```sh
dotnet run --project src/FlappyBird
```

## Layout

- `src/FlappyBird/Game` — game rules and physics, no drawing (so training can run without a window)
- `src/FlappyBird/Ai` — the brain (wraps `Mlp`) and the genetic algorithm
- `src/FlappyBird/Rendering` — Raylib drawing
