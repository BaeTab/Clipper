using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Clipper.Models;
using Clipper.Services;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;

namespace Clipper.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly StorageService _storage;
    private readonly SearchIndex _index;
    public ObservableCollection<ClipItem> Items { get; } = new();

    [ObservableProperty]
    private string? query;

    [ObservableProperty]
    private ClipItem? selectedItem;

    public MainViewModel(StorageService storage, SearchIndex index)
    {
        _storage = storage;
        _index = index;
        LoadInitial();
    }

    private void LoadInitial()
    {
        var recent = _storage.QueryRecent(500).ToList();
        foreach (var c in recent) Items.Add(c);
        _index.Rebuild(recent);
    }

    [RelayCommand]
    private void Search()
    {
        var result = _index.Search(Query, 500).ToList();
        Items.Clear();
        foreach (var r in result) Items.Add(r);
    }

    public void OnNewClip(ClipItem item)
    {
        _index.AddOrUpdate(item);
        Search();
    }

    [RelayCommand]
    private void CopySelected()
    {
        if (SelectedItem?.Text != null)
        {
            System.Windows.Clipboard.SetText(SelectedItem.Text);
        }
    }

    [RelayCommand]
    private async Task DeleteSelected(ClipItem? target)
    {
        Debug.WriteLine($"DeleteSelected invoked param? {(target!=null)}");
        target ??= SelectedItem;
        if (target == null) return;
        await _storage.DeleteAsync(target.Id);
        _index.Remove(target.Id);
        if (!string.IsNullOrWhiteSpace(target.ImagePath) && File.Exists(target.ImagePath))
        {
            try { File.Delete(target.ImagePath!); } catch { }
        }
        var existing = Items.FirstOrDefault(c => c.Id == target.Id);
        if (existing != null) Items.Remove(existing);
        if (SelectedItem == target) SelectedItem = Items.FirstOrDefault();
    }

    [RelayCommand]
    private async Task DeleteCurrent()
    {
        await DeleteSelected(SelectedItem);
    }

    [RelayCommand]
    private async Task TogglePin(ClipItem? target)
    {
        Debug.WriteLine($"TogglePin invoked param? {(target!=null)}");
        target ??= SelectedItem;
        if (target == null) return;
        var newPin = !target.Pinned;
        await _storage.SetPinnedAsync(target.Id, newPin);
        target.Pinned = newPin;
        target.UpdatedUtc = System.DateTime.UtcNow;
        _index.AddOrUpdate(target);
        Search();
    }

    [RelayCommand]
    private async Task TogglePinCurrent()
    {
        await TogglePin(SelectedItem);
    }
}
