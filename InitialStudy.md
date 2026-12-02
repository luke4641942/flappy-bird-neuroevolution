# Neural Network Fundamentals
 
Notes taken while working through [3Blue1Brown's Neural Networks series](https://3blue1brown.com/topics/neural-networks)
(Grant Sanderson), chapters 1–4. Written up as reference for the from-scratch
implementation in this repository.
 
The running example throughout is handwritten digit recognition on MNIST.
 
---
 
## 1. Neurons
 
- A neuron is a thing that holds a number.
- That number is its **activation**.
- A neuron is "lit up" when its activation is high.
### Structure
 
| Layer | Neurons | Why |
|---|---|---|
| Input | 784 | one per pixel of a 28×28 image |
| Hidden | 2 layers of 16 | arbitrary — chosen to be small enough to reason about |
| Output | 10 | one per digit, 0 through 9 |
 
Activations in one layer bring about activations in the next.
 
### Neurons as functions
 
A neuron takes the outputs of every neuron in the previous layer and emits a
single number between 0 and 1.
 
---
 
## 2. Weights and Biases
 
### Weights
 
- Weights are assigned to the **connections between** neurons, not to the neurons themselves.
- Each neuron takes every activation from the previous layer and computes their
  weighted sum.
- Weights can be visualised as a grid, same shape as the input image — positive
  weights bright, negative weights dark.
Two consequences worth holding onto:
 
- If you set every weight to zero except some positive weights in one region,
  then taking the weighted sum **just amounts to adding up the pixel values in
  the region you care about**. That region is what the neuron is looking for.
- Picking up on an *edge* means attaching positive weights to one region and
  **negative weights to the surrounding pixels** — the neuron fires when there's
  something here and nothing next to it.
The weighted sum is unbounded, so it's squashed into 0–1 (classically with the
sigmoid function). The activation is then a measure of how positive the relevant
weighted sum is.
 
### Biases
 
- The weighted sum might need to clear some threshold before the neuron should
  fire — say you want it above 10 before it counts as active.
- The bias is added to the weighted sum to shift that threshold.
- Every neuron has its own bias.
### The maths
 
- Organise all activations of a layer into a column vector.
- Organise all weights into a matrix, where **each row corresponds to one neuron
  in the next layer** and holds its weights to every neuron in the current one.
- Organise all biases into a vector and add it to the product.
- Apply the activation function elementwise.
```
a^(L) = σ( W^(L) · a^(L-1) + b^(L) )
```
 
So one layer is a matrix multiply, a vector add, and a nonlinearity. That's it.
 
### ReLU vs sigmoid
 
| | |
|---|---|
| Sigmoid | squashes to 0–1; models a biological "activated or not" neuron |
| ReLU | `max(0, a)` |
 
Sigmoid networks turned out to be difficult to train, particularly deep ones.
ReLU learns better and is the modern default.
 
---
 
## 3. Cost and Gradient Descent
 
### Cost function
 
A cost function is how you tell the network that what it produced was not what
you wanted.
 
Note the two different functions in play, and their shapes:
 
| | Input | Output |
|---|---|---|
| The network | 784 numbers | 10 numbers |
| The cost function | 13,002 parameters | 1 number |
 
That 13,002 is every weight and bias in the network:
 
```
(784×16 + 16) + (16×16 + 16) + (16×10 + 10) = 13,002
```
 
### Minimising it
 
- Find the minimum by starting anywhere and working out which direction steps
  downhill, using the gradient.
- This finds a **local** minimum, not necessarily the global one.
- Step sizes are proportional to the slope, so steps get smaller as the slope
  flattens out. This stops you overshooting the bottom.
This is **gradient descent**.
 
> **A network "learning" is just minimising a cost function.**
 
---
 
## 4. What the Network Actually Learns
 
- The demo network reaches around 98% accuracy on the test set.
- Hand it a random noise image and it will still confidently name a digit.
- So while it can recognise digits, **it has no idea how to draw one**. Its
  entire universe is this narrow training set — it has learned to discriminate,
  not to represent.
- How you structure your dataset gets you to accuracy faster than throwing
  capacity at the problem.
---
 
## 5. Backpropagation
 
Backpropagation is the algorithm for computing that complicated gradient.
 
- The **magnitude** of each value in the gradient tells you how sensitive the
  cost is to that particular weight or bias.
- The **size of each nudge** is proportional to how much that parameter needs to
  move — you change what gives you the most impact per unit of change.
The central intuition:
 
> **The biggest strengthening of connections happens between neurons which are
> the most active, and the ones we wish to become more active.**
 
Two constraints that make the whole thing work:
 
- **You cannot change activations directly. Only weights and biases.**
- Each output neuron has its own opinion about what should change in the last
  hidden layer, and those opinions disagree.
So the desires of every output neuron are **summed** to decide what happens to
the second-to-last layer, weighted by the corresponding connection strengths and
by how much each output neuron needs to move. Then you recurse backwards through
the layers.
 
That collection of averaged nudges to every weight and bias is (loosely) the
negative gradient of the cost function.
 
### Mini-batches
 
Computing the gradient across **every** training example before taking a single
step is plain gradient descent, and it's painfully slow — one weight update per
full pass through 60,000 images.
 
**Stochastic gradient descent** is the fix:
 
1. Shuffle the training data.
2. Split it into mini-batches.
3. Compute each step from one mini-batch rather than the whole dataset.
Each step points in a slightly wrong direction, because a small batch isn't the
whole dataset — but it's right on average, and you take thousands of steps in the
time full-batch descent takes one.
 
This needs a lot of training data to work well, and sourcing that data is one of
the real challenges of modern machine learning.
 
---
 
## 6. The Calculus Behind Backprop
 
Notation: `w^(L)` is a weight in layer `L`, `z^(L)` the weighted sum before
activation, `a^(L)` the activation after it, `y` the desired output, `σ'` the
derivative of the activation function.
 
```
z^(L) = w^(L) · a^(L-1) + b^(L)
 
a^(L) = σ( z^(L) )
```
 
For a single training example, the cost is:
 
```
C_0 = ( a^(L) - y )²
```
 
### Sensitivity of the cost to one weight
 
A tiny nudge `∂w` causes a resulting nudge `∂C`. The chain rule gives the
sensitivity of `C` to small changes in `w^(L)`:
 
```
  ∂C_0        ∂z^(L)       ∂a^(L)       ∂C_0
 ------  =   ------   ·   ------   ·   ------
 ∂w^(L)      ∂w^(L)       ∂z^(L)       ∂a^(L)
```
 
Each component:
 
```
∂z^(L) / ∂w^(L)  =  a^(L-1)
 
∂a^(L) / ∂z^(L)  =  σ'( z^(L) )
 
∂C_0   / ∂a^(L)  =  2( a^(L) - y )
```
 
Note the first term: the gradient for a weight is scaled by the activation
feeding into it. **A connection from an inactive neuron barely moves** — which is
the formal version of the intuition above.
 
This is the cost for a *single* training example. That example contributes one
entry to the gradient vector; the full gradient averages over all of them:
 
```
  ∂C          1    n-1    ∂C_k
 ------  =   ---    Σ    ------
 ∂w^(L)       n    k=0   ∂w^(L)
```
 
### Sensitivity to the bias
 
Identical, but swap the `∂z/∂w` term for `∂z/∂b`, which is just 1:
 
```
∂C_0 / ∂b^(L)  =  σ'( z^(L) ) · 2( a^(L) - y )
```
 
### Propagating back a layer
 
The chain-ruled expression for how sensitive the cost is to a specific weight
looks the same in every layer — that's what makes the algorithm recursive.
 
The one thing that changes is the derivative of the cost with respect to an
activation in layer `L-1`. That neuron influences the cost through **multiple
routes**, because it connects to several neurons in layer `L`. So you sum over
all of them:
 
```
   ∂C_0
 --------  =   Σ   w_j^(L) · σ'( z_j^(L) ) · 2( a_j^(L) - y_j )
 ∂a^(L-1)      j
```
 
Once you have that, you have everything needed to repeat the same computation one
layer down. That's backpropagation.
 
---
 
## Source
 
- [3Blue1Brown — Neural Networks](https://3blue1brown.com/topics/neural-networks)
- [Karpathy — Neural Networks: Zero to Hero](https://karpathy.ai/zero-to-hero.html)
  (next step: building the autograd engine)
 
