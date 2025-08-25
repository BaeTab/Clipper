using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Clipper.Models;
using Clipper.Services;
using System.Linq;

namespace Clipper.ViewModels;

public partial class QuickPasteViewModel : ObservableObject
{
    private readonly SearchIndex _index;
    private readonly PasteService _paste;

    public ObservableCollection<ClipItem> Results { get; } = new();

    [ObservableProperty]
    private string? query;

    [ObservableProperty]
    private ClipItem? selected;

    public QuickPasteViewModel(SearchIndex index, PasteService paste)
    {
        _index = index;
        _paste = paste;
        Refresh();
    }

    partial void OnQueryChanged(string? value)
    {
        Refresh();
    }

    private void Refresh()
    {
        var list = _index.Search(Query, 30).ToList();
        Results.Clear();
        foreach (var r in list) Results.Add(r);
        Selected = Results.FirstOrDefault();
    }

    [RelayCommand]
    private async Task PasteSelected()
    {
        if (Selected?.Text != null)
        {
            await _paste.PasteTextAsync(Selected.Text, preserveFormatting:false);
        }
    }
}
