using System;
using System.Collections.Generic;
using System.Reflection;
using Blast.Core.Interfaces;
using Blast.Core.Results;

namespace EmojiPicker.Fluent.Plugin;

/// <summary>
/// Search result wrapping a single emoji/kaomoji/symbol entry.
/// The <see cref="Context"/> is the character itself (used for copy operations).
/// </summary>
public sealed class EmojiPickerSearchResult : SearchResultBase
{
    /// <summary>
    /// Cached reflection probe: null = not checked yet, true/false = result.
    /// </summary>
    private static bool? s_fontFamilySupported;
    private static PropertyInfo s_fontFamilyProp;

    public EmojiPickerSearchResult(
        string searchAppName,
        string character,
        string name,
        string category,
        string searchedText,
        double score,
        IList<ISearchOperation> supportedOperations,
        ICollection<SearchTag> tags) : base(
            searchAppName,
            character,          // ResultName = the emoji character (what gets copied)
            searchedText,
            category,           // ResultType = category name
            score,
            supportedOperations,
            tags)
    {
        DisplayedName = $"{character}  {name}";
        AdditionalInformation = category;
        ShowAdditionalInformation = true;
        Context = character; // Copy operations use Context
        SearchObjectId = character + ":" + name;
        PinUniqueId = "EmojiPicker:" + character;
        UseIconGlyph = true;
        ShouldCacheResult = true;

        // Kaomoji are multi-character text faces — they look weird as icon glyphs,
        // so always use the MDL2 fallback for them.
        // For real emoji/symbols, if the host supports FontFamilyName (nightly Fluent Search),
        // render the character itself as the icon using Segoe UI Emoji.
        if (category != "Kaomoji" && TrySetFontFamily("Segoe UI Emoji"))
        {
            IconGlyph = character;
        }
        else
        {
            IconGlyph = GetCategoryGlyph(category);
        }
    }

    /// <summary>
    /// Attempts to set FontFamilyName via reflection. Returns true if the property
    /// exists and is settable on the current Fluent Search host version.
    /// Result is cached after the first probe so reflection cost is paid only once.
    /// </summary>
    private bool TrySetFontFamily(string fontFamily)
    {
        if (s_fontFamilySupported == false)
            return false;

        if (s_fontFamilySupported == true)
        {
            s_fontFamilyProp!.SetValue(this, fontFamily);
            return true;
        }

        // First call: probe via reflection
        try
        {
            PropertyInfo prop = GetType().GetProperty(
                "FontFamilyName",
                BindingFlags.Public | BindingFlags.Instance);

            if (prop is { CanWrite: true })
            {
                prop.SetValue(this, fontFamily);
                s_fontFamilyProp = prop;
                s_fontFamilySupported = true;
                return true;
            }
        }
        catch
        {
            // Reflection failed — property not available
        }

        s_fontFamilySupported = false;
        return false;
    }

    /// <summary>
    /// Returns a Segoe MDL2 Assets glyph matching the entry category.
    /// Used as fallback when FontFamilyName is not available.
    /// </summary>
    private static string GetCategoryGlyph(string category) => category switch
    {
        "Smileys"      => "\uE76E", // Emoji
        "Hearts"       => "\uEB51", // Heart
        "Hands"        => "\uE8FB", // Accept (checkmark-hand)
        "People"       => "\uE77B", // Contact
        "Animals"      => "\uE8D6", // MapPin (paw-like)
        "Food"         => "\uECAD", // EatAt
        "Nature"       => "\uE8BE", // MapLayers
        "Travel"       => "\uE709", // Airplane
        "Activities"   => "\uE7FC", // Game
        "Flags"        => "\uE129", // Flag
        "Objects"      => "\uE74C", // Lightbulb-like
        "Kaomoji"      => "\uE8D4", // Characters
        "Arrows"       => "\uE72A", // Forward arrow
        "Math"         => "\uE94F", // Calculator
        "Currency"     => "\uE8A1", // Shop
        "Punctuation"  => "\uE8AC", // Font
        "Letters"      => "\uE8D2", // Font size
        "Technical"    => "\uE765", // Keyboard
        "Misc"         => "\uE734", // Favorite star
        "Box"          => "\uE80A", // Grid
        "Super"        => "\uE8EF", // Superscript
        "Sub"          => "\uE8EF", // Subscript
        "Fractions"    => "\uED58", // Half-circle
        _              => "\uE76E"  // Default: Emoji
    };

    protected override void OnSelectedSearchResultChanged()
    {
    }
}
