using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Clipper.Models;

namespace Clipper.Services;

public record UpsertResult(long Id, bool Merged);

public class StorageService : IDisposable
{
    private readonly string _baseDir;
    private readonly string _dbPath;
    private readonly object _lock = new();
    private List<ClipItem> _items = new();
    private long _nextId = 1;

    public StorageService(string baseDir)
    {
        _baseDir = baseDir;
        Directory.CreateDirectory(_baseDir);
        _dbPath = Path.Combine(_baseDir, "clips.json");
        Load();
    }

    private void Load()
    {
        if (File.Exists(_dbPath))
        {
            try
            {
                var json = File.ReadAllText(_dbPath);
                var list = JsonSerializer.Deserialize<List<ClipItem>>(json) ?? new();
                _items = list;
                _nextId = (_items.Max(i => (long?)i.Id) ?? 0) + 1;
            }
            catch { _items = new(); }
        }
    }

    private void Save()
    {
        try
        {
            var json = JsonSerializer.Serialize(_items);
            File.WriteAllText(_dbPath, json);
        }
        catch { }
    }

    public IEnumerable<ClipItem> QueryRecent(int count)
    {
        lock (_lock)
        {
            return _items.OrderByDescending(i => i.UpdatedUtc).Take(count).Select(c => c).ToList();
        }
    }

    public async Task<UpsertResult> UpsertAsync(ClipItem item, bool mergeByContent)
    {
        return await Task.Run(() =>
        {
            lock (_lock)
            {
                if (mergeByContent && !string.IsNullOrWhiteSpace(item.Text))
                {
                    var dup = _items.FirstOrDefault(i => i.Text == item.Text);
                    if (dup != null)
                    {
                        dup.DuplicateCount++;
                        dup.UpdatedUtc = DateTime.UtcNow;
                        Save();
                        return new UpsertResult(dup.Id, true);
                    }
                }
                item.Id = _nextId++;
                if (item.CreatedUtc == default) item.CreatedUtc = DateTime.UtcNow;
                item.UpdatedUtc = DateTime.UtcNow;
                _items.Add(item);
                Save();
                return new UpsertResult(item.Id, false);
            }
        });
    }

    public async Task DeleteAsync(long id)
    {
        await Task.Run(() =>
        {
            lock (_lock)
            {
                _items.RemoveAll(i => i.Id == id);
                Save();
            }
        });
    }

    public async Task SetPinnedAsync(long id, bool pinned)
    {
        await Task.Run(() =>
        {
            lock (_lock)
            {
                var it = _items.FirstOrDefault(i => i.Id == id);
                if (it != null)
                {
                    it.Pinned = pinned;
                    it.UpdatedUtc = DateTime.UtcNow;
                    Save();
                }
            }
        });
    }

    public void Dispose() { }
}
