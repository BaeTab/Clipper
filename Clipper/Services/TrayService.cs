using System;

namespace Clipper.Services;

public class TrayService : IDisposable
{
    public event EventHandler<bool>? PauseChanged;
    public event EventHandler? ExitRequested;

    public void TogglePause(bool paused) => PauseChanged?.Invoke(this, paused);
    public void RequestExit() => ExitRequested?.Invoke(this, EventArgs.Empty);
    public void Dispose() { }
}
