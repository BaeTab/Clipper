using System;
using System.Collections.Generic;
using System.Linq;
using Clipper.Models;

namespace Clipper.Services;

public class SearchIndex
{
    private readonly List<ClipItem> _items = new();

    public void Rebuild(IEnumerable<ClipItem> items)
    {
        _items.Clear();
        _items.AddRange(items);
    }

    public void AddOrUpdate(ClipItem item)
    {
        var existing = _items.FindIndex(c => c.Id == item.Id);
        if (existing >= 0) _items[existing] = item; else _items.Add(item);
    }

    public void Remove(long id)
    {
        _items.RemoveAll(i => i.Id == id);
    }

    public IEnumerable<ClipItem> Search(string? query, int limit)
    {
        IEnumerable<ClipItem> src = _items;
        if (!string.IsNullOrWhiteSpace(query))
        {
            var q = query.Trim();
            src = src.Where(i => (i.Text ?? string.Empty).Contains(q, StringComparison.OrdinalIgnoreCase));
        }
        // Pinned first then newest
        return src.OrderByDescending(i => i.Pinned).ThenByDescending(i => i.UpdatedUtc).Take(limit);
    }
}
