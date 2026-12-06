using NeuralNetworks.Engine;
using NeuralNetworks.Nn;

namespace NeuralNetworks.Experiments;

/// <summary>
/// Video 1:51–2:14: a tiny dataset, a loss function, and gradient descent to train an MLP.
/// </summary>
public static class Training
{
    public static void Run()
    {
        // 1:51 — the tiny dataset
        // TODO: xs (4 examples, 3 inputs each) and ys (the 4 desired targets)
        Value[][] xs = [
            [2.0, 3.0, -1.0],
            [3.0, -1.0, 0.5],
            [0.5, 1.0, 1.0],
            [1.0, 1.0, -1.0]
        ];
        Value[] ys = [1.0, -1.0, -1.0, 1.0];


        // TODO: the network, n = MLP(3, [4, 4, 1])
        var n = new Mlp(3, [4, 4, 1]);

        // // TODO: ypred = the network's output for each example in xs
        // var ypred = xs.Select(x => n.Call(x)[0]).ToArray();
        // // TODO: loss = sum of (yout - ygt)^2 over each prediction/target pair
        // var loss = ypred.Zip(ys, (yout, ygt) => (yout - ygt) * (yout - ygt)).Aggregate((total, l) => total + l);

        // loss.BackwardPass(); // compute the gradients of the loss with respect to all parameters

        // // 1:57 — parameters (add Parameters() to Neuron, Layer and Mlp first)
        // var parameters = n.Parameters();

        // // 2:01 — the training loop
        // // TODO: forward pass, zero the grads, backward pass, nudge each parameter
        // foreach (var p in parameters)
        // {
        //     p.Data += -0.01 * p.Grad; // nudge each parameter by a small amount in the direction of its gradient (+ || -)
        // }


        var finalPredictions = new Value[0];
        // Training Loop
        for (int i = 0; i < 100; i++) {
            // Forward pass
            var pred = xs.Select(x => n.Call(x)[0]).ToArray();
            if (i == 0) {
                Console.WriteLine($"Initial predictions: {string.Join(", ", pred.Select(p => p.Data))}");
            }
            var diff = pred.Zip(ys, (yout, ygt) => (yout - ygt) * (yout - ygt)).Aggregate((total, l) => total + l);
            // Zero the gradients
            foreach (var p in n.Parameters())
            {
                p.Grad = 0.0;
            }
            // Backward pass
            diff.BackwardPass();
            // Update parameters
            var parameters = n.Parameters();
            foreach (var p in parameters)
            {
                p.Data += -0.05 * p.Grad;
            }

            Console.WriteLine($"Iteration {i + 1}: Loss = {diff.Data}");
            finalPredictions = pred;
        }
        Console.WriteLine($"Final predictions: {string.Join(", ", finalPredictions.Select(p => p.Data))}");



    }
}
