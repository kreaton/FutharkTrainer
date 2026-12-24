using System.Text.Json;
using Microsoft.JSInterop;

namespace FutharkTrainer.Data;

public enum TrainMode { Learn, Read, Carve }

public sealed class Saved
{
    public string Row { get; set; } = "elder";
    /// <summary>The younger form to return to when "Later" is picked again.</summary>
    public string Younger { get; set; } = "long";
    public TrainMode Mode { get; set; } = TrainMode.Learn;
    /// <summary>Per row: the strength of every rune met so far.</summary>
    public Dictionary<string, Dictionary<string, int>> Strength { get; set; } = [];
}

/// <summary>The chosen row and the progress, shared by the pages and kept in the browser's localStorage.</summary>
public sealed class AppState(IJSRuntime js)
{
    private const string Key = "futharktrainer.state";
    private Task? _loading;

    public Saved Saved { get; private set; } = new();
    public RuneRow Row => RuneRows.Get(Saved.Row);

    public Dictionary<string, int> StrengthOf(RuneRow row)
    {
        if (!Saved.Strength.TryGetValue(row.Id, out var s)) Saved.Strength[row.Id] = s = [];
        return s;
    }

    public Task EnsureLoadedAsync() => _loading ??= LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", Key);
            if (json is not null && JsonSerializer.Deserialize<Saved>(json) is { } s) Saved = s;
        }
        catch (Exception ex) when (ex is JsonException or JSException) { }
    }

    public async Task SaveAsync()
    {
        // Private windows can refuse storage; the trainer still works for the visit.
        try { await js.InvokeVoidAsync("localStorage.setItem", Key, JsonSerializer.Serialize(Saved)); }
        catch (JSException) { }
    }

    public Task SetRowAsync(string id)
    {
        Saved.Row = id;
        if (id is "long" or "short") Saved.Younger = id;
        return SaveAsync();
    }
}
