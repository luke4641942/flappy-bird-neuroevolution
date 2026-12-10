// ============================================================
//                      CLAUDE WRITTEN
// ============================================================

using System.Diagnostics;
using Raylib_cs;

namespace FlappyBird;

/// <summary>
/// The 1-4 speed keys. Because every game step is exactly World.FixedDt, running 100 steps in a row
/// is identical to 100 normal frames, just without waiting for the screen.
/// Keys: 1 = 1x, 2 = 10x, 3 = 100x, 4 = MAX (as many steps as fit in each frame)
/// </summary>
public class SpeedControl
{
    private int _stepsPerFrame = 1;
    private bool _max;
    private int _lastSteps = 1;
    private const double FrameBudgetMs = 14; // MAX mode: simulate this long, leaving ~2ms of each 60fps frame for drawing
    private readonly Stopwatch _timer = new();

    /// <summary>Check the keys, then call step() as many times as the current speed allows.</summary>
    public void RunFrame(Action step)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.One))   { _stepsPerFrame = 1;   _max = false; }
        if (Raylib.IsKeyPressed(KeyboardKey.Two))   { _stepsPerFrame = 10;  _max = false; }
        if (Raylib.IsKeyPressed(KeyboardKey.Three)) { _stepsPerFrame = 100; _max = false; }
        if (Raylib.IsKeyPressed(KeyboardKey.Four))  { _max = true; }

        _timer.Restart();
        int steps = 0;
        while (_max ? _timer.Elapsed.TotalMilliseconds < FrameBudgetMs : steps < _stepsPerFrame)
        {
            step();
            steps++;
        }
        _lastSteps = steps;
    }

    public string Label => _max ? $"MAX ({_lastSteps * 60}x)" : $"{_stepsPerFrame}x";
}
