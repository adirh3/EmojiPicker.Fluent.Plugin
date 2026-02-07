namespace EmojiPicker.Fluent.Plugin;

/// <summary>
/// Represents a single searchable emoji, kaomoji, or symbol entry.
/// </summary>
public sealed class EmojiEntry
{
    public EmojiEntry(string character, string name, string category, string[] keywords)
    {
        Character = character;
        Name = name;
        Category = category;
        Keywords = keywords;
        // Pre-compute lowercase search fields for fast matching
        LowerName = name.ToLowerInvariant();
        LowerKeywords = new string[keywords.Length];
        for (int i = 0; i < keywords.Length; i++)
            LowerKeywords[i] = keywords[i].ToLowerInvariant();
    }

    /// <summary>The emoji/symbol character(s) to copy.</summary>
    public string Character { get; }

    /// <summary>Human-readable name.</summary>
    public string Name { get; }

    /// <summary>Category for grouping.</summary>
    public string Category { get; }

    /// <summary>Searchable keywords.</summary>
    public string[] Keywords { get; }

    // Pre-lowered for fast matching
    internal string LowerName { get; }
    internal string[] LowerKeywords { get; }
}
