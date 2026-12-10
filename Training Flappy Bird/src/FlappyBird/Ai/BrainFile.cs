// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

using System.Text.Json;

namespace FlappyBird.Ai;

/// <summary>
/// Saves a brain's weights to a small JSON file and loads them back.
/// A brain is just its numbers: Parameters() gives them in a fixed order, so saving is
/// "write each .Data" and loading is "make a new Brain and overwrite each .Data" (same idea as Clone).
/// </summary>
public static class BrainFile
{
    /// <summary>What's stored in the file: the weights plus where they came from.</summary>
    public record SavedBrain(int Score, int Generation, DateTime SavedAt, double[] Weights);

    /// <summary>best_brain.json in the FlappyBird project folder, wherever you run the program from.</summary>
    public static string DefaultPath { get; } = Path.Combine(FindProjectFolder(), "best_brain.json");

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static void Save(Brain brain, int score, int generation, string path)
    {
        var weights = brain.Mlp.Parameters().Select(p => p.Data).ToArray();
        var saved = new SavedBrain(score, generation, DateTime.Now, weights);
        File.WriteAllText(path, JsonSerializer.Serialize(saved, Options));
    }

    public static (Brain Brain, SavedBrain Info) Load(string path)
    {
        var saved = JsonSerializer.Deserialize<SavedBrain>(File.ReadAllText(path))
                    ?? throw new InvalidDataException($"Couldn't read a brain from {path}");

        var brain = new Brain();
        var parameters = brain.Mlp.Parameters();
        if (saved.Weights.Length != parameters.Length)
            throw new InvalidDataException(
                $"{path} has {saved.Weights.Length} weights but Brain has {parameters.Length}. Was the network shape changed?");

        for (int i = 0; i < parameters.Length; i++)
            parameters[i].Data = saved.Weights[i];

        return (brain, saved);
    }

    /// <summary>The saved brain's score, or -1 if there's no file yet (so anything beats it).</summary>
    public static int SavedScore(string path) =>
        File.Exists(path) ? JsonSerializer.Deserialize<SavedBrain>(File.ReadAllText(path))?.Score ?? -1 : -1;

    // The program runs from bin/<config>/net10.0/, so walk up until we find the .csproj.
    private static string FindProjectFolder()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (dir.GetFiles("FlappyBird.csproj").Length > 0) return dir.FullName;
        return Directory.GetCurrentDirectory();
    }
}
