namespace NeuralNetworks;

public static class ActivationFunctions
{
    public static double Sigmoid(double value) => 1.0 / (1.0 + Math.Exp(-value));
}
