# Flappy Bird Neuroevolution

A population of 100 birds teaches itself to play a flappy-bird-style game by **evolving neural networks**, written in C# with **no ML libraries**. Every bird's brain runs on an autograd engine and neural network library that I built from scratch first, while learning how backpropagation works.

<!-- VIDEOS: save the GIFs to "Training Flappy Bird/docs/images/" with these names and they appear here automatically. -->
<table>
  <tr>
    <th>Generation 1: random brains</th>
    <th>After ~30 minutes of training</th>
  </tr>
  <tr>
    <td><img src="Training%20Flappy%20Bird/docs/images/training_start.gif" alt="Generation 1: birds with random brains crash almost immediately" width="400"></td>
    <td><img src="Training%20Flappy%20Bird/docs/images/training_end.gif" alt="After training: birds fly through pipe after pipe" width="400"></td>
  </tr>
</table>

> **About the clips:** the right-hand clip was recorded after about **30 minutes** of training in real time, at generation 12, with birds past pipe 338 and the training cap risen from 100 to 400. Nothing is optimised: every bird's brain runs on my hand-written scalar autograd engine (one object per number, no tensors, no GPU), the game runs at normal speed with no fast-forward, and the evolution settings haven't been tuned. A tensor library or headless fast-forward would train in a fraction of the time.

## One million pipes

<p align="center">
  <img src="Training%20Flappy%20Bird/docs/images/one_million.gif" alt="Victory lap: the saved brain's bird crossing pipe 1,000,000" width="480">
</p>

The saved champion brain took **27 generations** of training and was only ever trained up to the **10,000-pipe** training cap. In the victory lap (one bird, no cap, on a random course it had never seen) it flew past **1,000,000 pipes**, 100× further than it was trained for. A pipe passes every 1.5 seconds of game time, so that's over **17 days of non-stop flying without a single mistake**. The run was fast-forwarded with the speed keys, then slowed to 1x to record the crossing.

## Highlights

- **Neuroevolution:** each bird has a 4 → 6 → 1 neural network. Every generation, the best 10% survive unchanged and the rest are mutated copies of them. No gradients are needed, only a survival score.
- **Generalises far beyond its training:** trained for 27 generations up to a 10,000-pipe cap, the best brain then flew **1,000,000+ pipes** on an unseen course.
- **Learns fast:** in a headless test run, the best bird went from crashing after **3.7 s** with a random brain to flying the full **2-minute** test limit by **generation 14**.
- **A training cap that rises with skill:** a generation ends when a bird reaches the cap. The cap rises whenever 10+ birds reach it, so the challenge grows as the birds improve (simple curriculum learning).
- **Built on my own engine:** the networks are made of the `Value`, `Neuron`, `Layer` and `Mlp` classes I wrote in [Learning Micrograd](Learning%20Micrograd/).
- **Designed for training:** the game logic has no drawing code, uses a fixed time step so results are reproducible, and runs 1 or 100 birds with the same code.

**[Full write-up: how the brain and the evolution work →](Training%20Flappy%20Bird/)**

## Foundations: backpropagation from scratch

Before this project I rebuilt Andrej Karpathy's [micrograd](https://github.com/karpathy/micrograd) in C#, following his lecture [*The spelled-out intro to neural networks and backpropagation*](https://www.youtube.com/watch?v=VMj-3S1tku0) and translating it from Python as I went.

- **`Value`:** a number that remembers how it was computed. It supports `+ - * / Pow Exp Tanh`, and `BackwardPass()` fills in every gradient in the graph using the chain rule.
- **`Neuron`, `Layer`, `Mlp`:** a multi-layer perceptron built entirely from `Value`s, so backprop works through the whole network automatically.
- **Training:** gradient descent takes a 3 → 4 → 4 → 1 network's loss from about 2.7 to under 0.01 in 100 steps. Each step is forward pass, zero the gradients, backward pass, update.
- **Verified:** the gradients were checked against numerical (finite-difference) derivatives.

<p>
  <img src="Learning%20Micrograd/docs/images/neuron_backprop.png" alt="Computation graph of a single neuron after backpropagation, showing each value's data and gradient">
</p>

**[Full write-up: the engine, training loop and Python → C# notes →](Learning%20Micrograd/)**

## Why two approaches?

The micrograd project trains with **backprop**, which needs a correct answer for every prediction. Flappy Bird has no "correct flap" for each frame, only "you crashed 3 seconds later". So the birds learn by **evolution**, which only needs a score. Both use the same network code; only the way the weights improve is different.

## Repo layout

| Folder | What's in it |
|---|---|
| [Training Flappy Bird](Training%20Flappy%20Bird/) | The game, the bird brains, and the genetic algorithm |
| [Learning Micrograd](Learning%20Micrograd/) | The autograd engine, neural network library, experiments and tests |

## Run it

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet run --project "Training Flappy Bird/src/FlappyBird"   # watch the birds train
dotnet run --project "Learning Micrograd/src/NeuralNetworks" # micrograd experiments
dotnet test FlappyBirdNeuroevolution.slnx                    # run the tests
```
