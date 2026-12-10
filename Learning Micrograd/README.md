# Neural Networks (C#)

A from-scratch C# rebuild of [micrograd](https://github.com/karpathy/micrograd): a tiny automatic-differentiation engine and a small neural network library built on top of it. It follows Andrej Karpathy's lecture [*The spelled-out intro to neural networks and backpropagation: building micrograd*](https://www.youtube.com/watch?v=VMj-3S1tku0), translated from Python to C#.

All code is written by hand (except the initial setup) to learn core neural network theory and test my understanding in this sandbox. It's also a chance to brush up on C# at the same time.

## Watch backprop happen

![Gradients flowing backwards through the neuron](docs/images/gradient_flow.gif)

```sh
dotnet run --project "Learning Micrograd/src/GradientFlow"   # from the repo root. Space = pause, Right arrow = step, R = restart
```

This animates the lecture's single neuron, `o = tanh(x1*w1 + x2*w2 + b)`, built with my `Value` class. After the forward pass it calls each node's real `Backward()` one at a time, so you can watch each gradient being passed back to the inputs, with the maths for each step written underneath. (The animation app was written by Claude; the engine it runs is mine.)

## Learning Tasks

- [x] Set up workspace and repo
- [x] Watch chapters 1-4 of 3Blue1Brown Deep Learning Chapters on YouTube
- [x] Build backprop engine
  - [x] Train a small MLP with gradient descent
- [ ] Test and prove engine
- [ ] Build visual

## What's inside

- **`Value`**: a single number that remembers how it was computed. It supports `+`, `-`, `*`, `/`, `Pow`, `Exp` and `Tanh`, and `BackwardPass()` fills in the gradient of every value in the graph automatically using the chain rule.
- **`Neuron`, `Layer`, `Mlp`**: a multi-layer perceptron built entirely out of `Value`s, so backpropagation works through the whole network with no extra code.
- **Training**: a 3 → 4 → 4 → 1 network learns a tiny 4-example dataset with gradient descent. The loss drops from about 2.7 to under 0.01 in 100 steps.
- **`GraphDrawer`**: draws any computation graph with Graphviz, showing each value's data and gradient.

## How training works

Training a neural network boils down to the same four steps, repeated:

1. **Forward pass**: run every input through the network to get its predictions, then measure how wrong they are with a single number, the **loss**. Here that's the sum of `(prediction − target)²` across all examples.
2. **Zero the gradients**: reset every weight's `Grad` to 0. Gradients add up (`+=`) on each backward pass, so without this step every pass would build on the previous one's.
3. **Backward pass**: call `loss.BackwardPass()`. Each weight's `Grad` now says how much the loss would change if that weight went up slightly.
4. **Update the parameters**: move each weight a small step *against* its gradient (`Data += -learningRate * Grad`), because the gradient points towards a bigger loss.

Then loop, either for a fixed number of steps or until the loss is small enough. Each pass, the loss goes down and the predictions move closer to the targets.

```csharp
for (int i = 0; i < 100; i++)
{
    // 1. Forward pass
    var predictions = xs.Select(x => n.Call(x)[0]).ToArray();
    var loss = predictions.Zip(ys, (yout, ygt) => (yout - ygt) * (yout - ygt)).Aggregate((total, l) => total + l);

    // 2. Zero the gradients
    foreach (var p in n.Parameters()) p.Grad = 0.0;

    // 3. Backward pass
    loss.BackwardPass();

    // 4. Update the parameters
    foreach (var p in n.Parameters()) p.Data += -0.05 * p.Grad;
}
```

Forgetting step 2 is a classic bug. It even happens in the lecture: the network still seems to learn, but the steps grow larger than they should.

## Results

### The activation function

Each neuron squashes its output into the range −1 to 1 with tanh:

![The tanh curve](docs/images/tanh.png)

### Forward pass through a single neuron

The neuron computes `o = tanh(x1*w1 + x2*w2 + b)`. Here tanh is broken down into `exp`, `+`, `-` and `**-1`, so every step is its own node. All gradients start at 0.

![Computation graph of a neuron](docs/images/neuron_firstpass.png)

### Backpropagation through a single neuron

After `o.BackwardPass()`, every node holds its gradient: how much a small change in that value would change the output `o`.

![Computation graph of a neuron with gradients](docs/images/neuron_backprop.png)

### Training a small network

A 3 → 4 → 4 → 1 network trained for 100 steps of gradient descent (learning rate 0.05) on 4 examples with targets `1, -1, -1, 1`:

```
Initial predictions: 0.2360, -0.5559, -0.0964, -0.0395
Iteration 1:   Loss = 2.6782
Iteration 2:   Loss = 1.9309
Iteration 3:   Loss = 1.3156
Iteration 4:   Loss = 0.8592
Iteration 5:   Loss = 0.5571
...
Iteration 96:  Loss = 0.0071
Iteration 97:  Loss = 0.0070
Iteration 98:  Loss = 0.0069
Iteration 99:  Loss = 0.0068
Iteration 100: Loss = 0.0068
Final predictions:   0.9699, -0.9685, -0.9514, 0.9500
```

The predictions start as random noise and end close to the targets. The weights start random, so the exact numbers change on every run, but the loss falls steadily each time.

<!-- TODO: add a loss curve image here once "Build visual" is done -->

## Python → C# translation notes

The lecture builds micrograd in Python in a Jupyter notebook, so every part of this repo was translated into C# while following along. This table shows how the parts that rely on Python features map onto C#:

| Python (micrograd) | C# (this repo) | Why |
|---|---|---|
| `__init__` | constructor `public Value(...)` | |
| `__repr__` | `public override string ToString()` | Controls what `Console.WriteLine` prints |
| `__add__`, `__mul__` | `public static Value operator +(Value a, Value b)` | Operator overloading |
| `__radd__`, `__rmul__` | not needed | An `implicit operator Value(double)` turns plain numbers into `Value`s on either side of an operator |
| `other ** -1` | `other.Pow(-1)` | C# has no `**` operator, and `^` is XOR |
| `self._backward = lambda: None` | `Action Backward = () => { }` | `Action` is a function with no inputs or outputs |
| `set(_children)` | `HashSet<Value>` | Compares by object, so the same `Value` used twice appears once |
| `sum(wi*xi for wi, xi in zip(w, x))` | `W.Zip(x, (w, xi) => w * xi).Aggregate(...)` | LINQ |
| `[nin] + nouts` | `[nin, .. nouts]` | Collection expression with spread |

## Running it

`src/NeuralNetworks/Program.cs` picks which experiment runs. Uncomment the one you want:

| Experiment | What it shows |
|---|---|
| `DerivativePlot` | Plots f(x) = 3x² − 4x + 5 |
| `ManualBackprop` | Backpropagation worked out by hand on a small expression |
| `NeuronExample` | Forward and backward pass through a single neuron, drawn as a graph |
| `MlpExample` | One forward pass through a 3 → 4 → 4 → 1 network |
| `Training` | Trains the network with gradient descent and prints the loss |

Then run, from the repo root:

```sh
dotnet run --project "Learning Micrograd/src/NeuralNetworks"
```

Run the tests:

```sh
dotnet test "Learning Micrograd/tests/NeuralNetworks.Tests"
```

Watch backprop animated (see the top of this page):

```sh
dotnet run --project "Learning Micrograd/src/GradientFlow"   # Space = pause, Right arrow = step, R = restart
```

In VS Code, you can also use **Terminal > Run Task... > dotnet test**.

## Project layout

```
src/NeuralNetworks/
  Engine/           Value: the autograd engine
  Nn/               Neuron, Layer, Mlp: the neural network library
  Experiments/      One file per section of the lecture
  Visualization/    GraphDrawer: draws computation graphs with Graphviz
  Program.cs        Chooses which experiment to run
src/GradientFlow/   Animated backprop through one neuron (Raylib, Claude written)
tests/NeuralNetworks.Tests/   Automated unit tests
docs/images/                  Images used in this README
```

## Requirements

- .NET 10 SDK
- [Graphviz](https://graphviz.org/), to draw computation graphs: `brew install graphviz`
- Visual Studio Code with the recommended C# Dev Kit extension

The .NET 10 SDK is installed for this user in `~/.dotnet`. Add it to the current shell's path with:

```sh
export PATH="$HOME/.dotnet:$PATH"
```

To make that setting persistent in the default macOS shell, add the same line to `~/.zprofile`, then restart VS Code. Alternatively, install the SDK system-wide with Homebrew:

```sh
brew install --cask dotnet-sdk
```
