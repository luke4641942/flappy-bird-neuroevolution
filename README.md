# Flappy Bird Neuroevolution

A population of 100 birds teaches itself to play a flappy-bird-style game by **evolving neural networks**, written in C# with **no ML libraries**. Every bird's brain runs on an autograd engine and neural network library that I built from scratch first, while learning how backpropagation works.

## One million pipes

<!-- VIDEO: one_million_brain.gif = the victory lap past pipe 1,000,000 with the brain panel and decision map showing -->
<p align="center">
  <img src="Training%20Flappy%20Bird/docs/images/one_million_brain.gif" alt="Victory lap: the champion bird flying past pipe 1,000,000, with its neural network firing live beside the game and the sky tinted green where it would flap" width="720">
</p>

>The saved champion brain took **27 generations** of training and was only ever trained up to the **10,000-pipe** training cap. In the victory lap (one bird, no cap, on a random course it had never seen) it flew past **1,000,000 pipes**, 100× further than it was trained for. A pipe passes every 1.5 seconds of game time, so that's over **17 days of non-stop flying without a single mistake**. The run was fast-forwarded with the speed keys, then slowed to 1x to record it past the million mark.

>**On the right is its brain, live:** the 4 inputs feed 6 hidden neurons, which feed the flap neuron, and each neuron lights up as it fires. The **green sky** marks everywhere this brain would flap if the bird were there. It forms a clean band just below each gap: the rule it learned, worked out from 4 numbers with no memory of the course.

## Training: from random brains to skilled flyers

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

## Highlights

- **Neuroevolution:** each bird has a 4 → 6 → 1 neural network. Every generation, the best 10% survive unchanged and the rest are mutated copies of them. No gradients are needed, only a survival score.
- **Generalises far beyond its training:** trained for 27 generations up to a 10,000-pipe cap, the best brain then flew **1,000,000+ pipes** on an unseen course.
- **Learns fast:** in a headless test run, the best bird went from crashing after **3.7 s** with a random brain to flying the full **2-minute** test limit by **generation 14**.
- **A training cap that rises with skill:** a generation ends when a bird reaches the cap. The cap rises whenever 10+ birds reach it, so the challenge grows as the birds improve (simple curriculum learning).
- **See inside the brain:** the victory lap draws the network live beside the game, with neurons lighting up as they fire, plus a decision map that tints the sky wherever the brain would flap.
- **Built on my own engine:** the networks are made of the `Value`, `Neuron`, `Layer` and `Mlp` classes I wrote in [Learning Micrograd](Learning%20Micrograd/).
- **Designed for training:** the game logic has no drawing code, uses a fixed time step so results are reproducible, and runs 1 or 100 birds with the same code.

**[Full write-up: how the brain and the evolution work →](Training%20Flappy%20Bird/)**

## Foundations: backpropagation from scratch

Before this project I rebuilt Andrej Karpathy's [micrograd](https://github.com/karpathy/micrograd) in C#, following his lecture [*The spelled-out intro to neural networks and backpropagation*](https://www.youtube.com/watch?v=VMj-3S1tku0) and translating it from Python as I went.

- **`Value`:** a number that remembers how it was computed. It supports `+ - * / Pow Exp Tanh`, and `BackwardPass()` fills in every gradient in the graph using the chain rule.
- **`Neuron`, `Layer`, `Mlp`:** a multi-layer perceptron built entirely from `Value`s, so backprop works through the whole network automatically.
- **Training:** gradient descent takes a 3 → 4 → 4 → 1 network's loss from about 2.7 to under 0.01 in 100 steps. Each step is forward pass, zero the gradients, backward pass, update.
- **Verified:** the gradients were checked against numerical (finite-difference) derivatives.
- **Watch it happen:** `GradientFlow` builds the lecture's neuron with my `Value` class and calls each node's real `Backward()` one step at a time, showing each gradient as it's passed back.

<p>
  <img src="Learning%20Micrograd/docs/images/gradient_flow.gif" alt="Gradients flowing backwards through a single neuron, each node showing its data and gradient, with the maths for the current step underneath">
</p>

**[Full write-up: the engine, training loop and Python → C# notes →](Learning%20Micrograd/)**

## Why two approaches?

The micrograd project trains with **backprop**, which needs a correct answer for every prediction. Flappy Bird has no "correct flap" for each frame, only "you crashed 3 seconds later". So the birds learn by **evolution**, which only needs a score. Both use the same network code; only the way the weights improve is different.

## Repo layout

| Folder | What's in it |
|---|---|
| [Training Flappy Bird](Training%20Flappy%20Bird/) | The game, the bird brains, and the genetic algorithm |
| [Learning Micrograd](Learning%20Micrograd/) | The autograd engine, neural network library, experiments, tests, and the gradient flow animation |

## Run it

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

Run these from the repo root:

```sh
dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird" -- victory          # the fully trained bird (1,000,000+ pipes)
dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird"                     # train your own from scratch
dotnet run -c Release --project "Training Flappy Bird/src/FlappyBird" -- victory latest   # fly the bird you just trained
dotnet run --project "Learning Micrograd/src/GradientFlow"                                # watch gradients flow backwards
dotnet run --project "Learning Micrograd/src/NeuralNetworks"                              # micrograd experiments
dotnet test FlappyBirdNeuroevolution.slnx                                                 # run the tests
```

> **Tip: press 1-4 to speed up Flappy Bird.** 1 = 1x, 2 = 10x, 3 = 100x, 4 = MAX (as fast as your machine allows). This works in training and in the victory lap. Training at 1x takes a long time, so use 3 or 4 and drop back to 1 to watch.

| Keys | Flappy Bird training | Flappy Bird victory lap | Gradient flow |
|---|---|---|---|
| 1-4 | Speed: 1x / 10x / 100x / MAX | Speed: 1x / 10x / 100x / MAX | |
| M | | Toggle the decision map | |
| R | | New run on a fresh course | Restart |
| Space | | | Pause / resume |
| Right arrow | | | Next step |
