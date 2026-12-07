namespace NeuralNetworks.Engine;

/// <summary>
/// A single scalar value that remembers how it was computed, so gradients can be
/// backpropagated through it. The C# version of micrograd's Value class.
/// </summary>
public class Value
{
    public double Data { get; set; }

    /// <summary>
    /// Derivative of the final output with respect to this value: how much a small
    /// change here would change the output. Starts at 0, filled in by backpropagation.
    /// </summary>
    public double Grad { get; set; }

    public string Label { get; set; }

    /// <summary>The operation that produced this value ("+", "*"), or "" for an input.</summary>
    public string Op { get; }

    /// <summary>
    /// The Values this one was computed from. Compares by object, not by number, so two
    /// different Values that are both 4 are kept; only the exact same Value used twice
    /// (e.g. a + a) appears once.
    /// </summary>
    public IReadOnlySet<Value> Prev { get; }

    /// <summary>
    /// Pushes this value's Grad back to its children. Each operation sets its own version;
    /// for an input value (no children) it does nothing.
    /// </summary>
    public Action Backward { get; private set; }


    public Value(double data, string op = "", string label = "", params Value[] children)
    {
        Backward = () => { }; // default: do nothing
        Data = data;
        Op = op;
        Label = label;
        Prev = new HashSet<Value>(children);
    }

    public static implicit operator Value(double d) => new Value(d);

    public static Value operator +(Value a, Value b) {
        var output = new Value(a.Data + b.Data, "+", "", a, b);
        output.Backward = () => {
            a.Grad += 1.0 * output.Grad;
            b.Grad += 1.0 * output.Grad;
        };
        return output;
    }

    public static Value operator -(Value a, Value b) {
        var output = new Value(a.Data - b.Data, "-", "", a, b);
        output.Backward = () => {
            a.Grad += 1.0 * output.Grad;
            b.Grad += -1.0 * output.Grad;
        };
        return output;
    }

    public static Value operator *(Value a, Value b) {
        var output = new Value(a.Data * b.Data, "*", "", a, b);
        output.Backward = () => {
            a.Grad += b.Data * output.Grad;
            b.Grad += a.Data * output.Grad;
        };
        return output;
    }

    public static Value exp(Value a) {
        var output = new Value(Math.Exp(a.Data), "exp", "", a);
        output.Backward = () => {
            a.Grad += output.Data * output.Grad;
        };
        return output;
    }

    /// <summary>Raises this value to a plain-number power, e.g. x.Pow(2) or x.Pow(-1).</summary>
    public Value Pow(double exponent)
    {
        var output = new Value(Math.Pow(Data, exponent), $"**{exponent}", "", this);
        output.Backward = () =>
        {
            // Power rule: d/dx x^n = n * x^(n-1)
            Grad += exponent * Math.Pow(Data, exponent - 1) * output.Grad;
        };
        return output;
    }

    public static Value operator /(Value a, Value b) => a * b.Pow(-1);


    public static List<Value> buildTopo(Value v) {
        var topo = new List<Value>();
        var visited = new HashSet<Value>();
        void Build(Value node) {
            if (!visited.Contains(node)) {
                visited.Add(node);
                foreach (var child in node.Prev) {
                    Build(child);
                }
                topo.Add(node);
            }
        }
        Build(v);
        return topo;
    }

    public void BackwardPass() {
        Grad = 1.0; // seed the gradient of the output node
        var topo = buildTopo(this);
        topo.Reverse(); // reverse to go from output to inputs
        foreach (var node in topo) {
            node.Backward();
        }
    }

    /// <summary>
    /// Squashes the value into the range -1 to 1. This is the neuron's activation function.
    /// Its only child is this Value.
    /// </summary>
    public Value Tanh() {
        var output = new Value(Math.Tanh(Data), "tanh", "", this);
        output.Backward = () => {
            this.Grad += (1 - Math.Pow(output.Data, 2)) * output.Grad;
        };
        return output;
    }

    public override string ToString() => $"Value(data={Data}, op={Op}, label={Label}, grad={Grad})";

    public string PrevToString() => $"Prev({string.Join(", ", Prev)})";
}
