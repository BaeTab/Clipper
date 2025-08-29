using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Clipper.Models;

namespace Clipper.Services;

public class ClipCapturedEventArgs : EventArgs
{
    public ClipItem Item { get; }
    public ClipCapturedEventArgs(ClipItem item) => Item = item;
}

public class ClipboardListener : IDisposable
{
    private HwndSource? _source;
    private bool _paused;

    private const int WM_CLIPBOARDUPDATE = 0x031D;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool AddClipboardFormatListener(IntPtr hwnd);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

    public event EventHandler<ClipCapturedEventArgs>? ClipCaptured;

    public void Attach(Window window)
    {
        var helper = new WindowInteropHelper(window);
        if (helper.Handle == IntPtr.Zero)
        {
            window.SourceInitialized += (_, _) => Attach(window);
            return;
        }
        _source = HwndSource.FromHwnd(helper.Handle);
        _source?.AddHook(WndProc);
        AddClipboardFormatListener(helper.Handle);
    }

    public void SetPaused(bool paused) => _paused = paused;

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_CLIPBOARDUPDATE && !_paused)
        {
            try
            {
                if (System.Windows.Clipboard.ContainsText())
                {
                    var text = System.Windows.Clipboard.GetText();
                    var now = DateTime.UtcNow;
                    var item = new ClipItem
                    {
                        Id = 0, // will be set by storage
                        Type = ClipType.Text,
                        Text = text,
                        CreatedUtc = now,
                        UpdatedUtc = now,
                        DuplicateCount = 1
                    };
                    ClipCaptured?.Invoke(this, new ClipCapturedEventArgs(item));
                }
            }
            catch { /* ignore clipboard exceptions (locked etc.) */ }
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_source != null)
        {
            try { RemoveClipboardFormatListener(_source.Handle); } catch { }
            _source.RemoveHook(WndProc);
            _source = null;
        }
    }
}
