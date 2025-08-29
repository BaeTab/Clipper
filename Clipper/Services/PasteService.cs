using System.Threading.Tasks;
using System.Windows;

namespace Clipper.Services;

public class PasteService
{
    public Task PasteTextAsync(string text, bool preserveFormatting)
    {
        // For now just set clipboard (real paste would simulate key events)
        if (preserveFormatting)
            System.Windows.Clipboard.SetText(text, System.Windows.TextDataFormat.Text);
        else
            System.Windows.Clipboard.SetText(text);
        return Task.CompletedTask;
    }
}
