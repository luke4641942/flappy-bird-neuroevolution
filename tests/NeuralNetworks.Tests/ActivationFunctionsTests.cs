using NeuralNetworks;
using Xunit;

namespace NeuralNetworks.Tests;

public class ActivationFunctionsTests
{
    [Theory]
    [InlineData(0, 0.5)]
    [InlineData(2, 0.8807970779778823)]
    [InlineData(-2, 0.11920292202211755)]
    public void Sigmoid_ReturnsExpectedValue(double input, double expected)
    {
        Assert.Equal(expected, ActivationFunctions.Sigmoid(input), precision: 12);
    }
}
