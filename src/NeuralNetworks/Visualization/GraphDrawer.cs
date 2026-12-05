using System.Diagnostics;
using System.Globalization;
using System.Text;
using NeuralNetworks.Engine;

namespace NeuralNetworks.Visualization;

/// <summary>
/// The C# version of the video's trace() and draw_dot(): walks a Value's graph
/// and draws it with Graphviz (brew install graphviz).
/// </summary>
public static class GraphDrawer
{
    /// <summary>
    /// Collects every node and edge reachable from root, following Prev backwards.
    /// An edge (child, parent) means "child was used to make parent".
    /// </summary>
    public static (HashSet<Value> Nodes, HashSet<(Value Child, Value Parent)> Edges) Trace(Value root)
    {
        var nodes = new HashSet<Value>();
        var edges = new HashSet<(Value, Value)>();

        void Build(Value v)
        {
            if (nodes.Add(v)) // Add returns false if v was already in the set
            {
                foreach (var child in v.Prev)
                {
                    edges.Add((child, v));
                    Build(child);
                }
            }
        }

        Build(root);
        return (nodes, edges);
    }

    /// <summary>
    /// Builds the Graphviz DOT text for root's graph (left to right, like the video).
    /// </summary>
    public static string DrawDot(Value root)
    {
        var (nodes, edges) = Trace(root);

        // Python uses id(n) as each node's name. C# has no id(), so number the nodes instead.
        var ids = new Dictionary<Value, string>();
        foreach (var n in nodes) ids[n] = $"n{ids.Count}";

        var dot = new StringBuilder();
        dot.AppendLine("digraph {");
        dot.AppendLine("  rankdir=LR;");

        foreach (var n in nodes)
        {
            string uid = ids[n];
            string label = string.Format(CultureInfo.InvariantCulture,
                "{{ {0} | data {1:F4} | grad {2:F4} }}", n.Label, n.Data, n.Grad);
            dot.AppendLine($"  {uid} [label=\"{label}\", shape=record];");

            // If this value came from an operation, add a small node for the op (+ or *)
            // and point it at the value.
            if (!string.IsNullOrEmpty(n.Op))
            {
                dot.AppendLine($"  {uid}op [label=\"{n.Op}\"];");
                dot.AppendLine($"  {uid}op -> {uid};");
            }
        }

        // Connect each child to its parent's op node (or straight to the parent if it has no op).
        foreach (var (child, parent) in edges)
        {
            string target = string.IsNullOrEmpty(parent.Op) ? ids[parent] : ids[parent] + "op";
            dot.AppendLine($"  {ids[child]} -> {target};");
        }

        dot.AppendLine("}");
        return dot.ToString();
    }

    /// <summary>
    /// Writes the graph to fileName (e.g. "graph.svg") using Graphviz's dot command.
    /// </summary>
    public static void Save(Value root, string fileName = "graph.svg")
    {
        string format = Path.GetExtension(fileName).TrimStart('.');
        var startInfo = new ProcessStartInfo("dot", $"-T{format} -o \"{fileName}\"")
        {
            RedirectStandardInput = true,
            UseShellExecute = false,
        };

        try
        {
            using var process = Process.Start(startInfo)!;
            process.StandardInput.Write(DrawDot(root));
            process.StandardInput.Close();
            process.WaitForExit();
            Console.WriteLine($"Saved {fileName}");
        }
        catch (System.ComponentModel.Win32Exception)
        {
            Console.WriteLine("Graphviz isn't installed. Run: brew install graphviz");
        }
    }
}
