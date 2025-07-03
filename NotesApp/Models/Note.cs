using SQLite;
using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace NotesApp.Models;

public partial class Note : ObservableObject
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string content = string.Empty;

    public DateTime CreatedTime { get; set; } = DateTime.Now;
    public int? FolderId { get; set; }

    public string ImagesJson { get; set; } = string.Empty;

    [Ignore]
    public List<byte[]> Images
    {
        get => string.IsNullOrEmpty(ImagesJson)
            ? new List<byte[]>()
            : System.Text.Json.JsonSerializer.Deserialize<List<byte[]>>(ImagesJson) ?? new List<byte[]>();
        set => ImagesJson = System.Text.Json.JsonSerializer.Serialize(value);
    }

    [Ignore]
    public byte[]? FirstImage => Images.Count > 0 ? Images[0] : null;

    [Ignore]
    public string FirstLine => Content?.Split('\n').FirstOrDefault() ?? string.Empty;
    public DateTime? ReminderTime { get; set; }
}