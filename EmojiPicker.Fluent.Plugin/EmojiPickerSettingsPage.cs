using Avalonia.Media;
using Blast.API.Settings;
using Blast.Core.Objects;

namespace EmojiPicker.Fluent.Plugin;

public sealed class EmojiPickerSettingsPage : SearchApplicationSettingsPage
{
    public EmojiPickerSettingsPage(SearchApplicationInfo appInfo) : base(appInfo)
    {
        SettingLevel = 2;
        IconGlyphColor = Brushes.Gold;
    }

    [Setting(
        Name = nameof(IncludeEmojis),
        DisplayedName = "Include emojis",
        Description = "Show emoji results (faces, hearts, hands, objects, animals, etc.)",
        SettingCategoryName = "Categories",
        IconGlyph = "\uE76E",
        DefaultValue = true)]
    public bool IncludeEmojis { get; set; } = true;

    [Setting(
        Name = nameof(IncludeKaomoji),
        DisplayedName = "Include kaomoji",
        Description = "Show kaomoji text emoticons like (◕‿◕), ( ͡° ͜ʖ ͡°), ¯\\_(ツ)_/¯",
        SettingCategoryName = "Categories",
        IconGlyph = "\uE8D4",
        DefaultValue = true)]
    public bool IncludeKaomoji { get; set; } = true;

    [Setting(
        Name = nameof(IncludeSymbols),
        DisplayedName = "Include symbols",
        Description = "Show special symbols: math (∑, π, √), arrows (→), currency ($, €, £), fractions (½), accented letters, and more",
        SettingCategoryName = "Categories",
        IconGlyph = "\uE8EF",
        DefaultValue = true)]
    public bool IncludeSymbols { get; set; } = true;

    [Setting(
        Name = nameof(ShowPopularOnEmpty),
        DisplayedName = "Show popular on empty search",
        Description = "Show popular emojis when using the emoji tag without search text",
        SettingCategoryName = "Search",
        IconGlyph = "\uE734",
        DefaultValue = true)]
    public bool ShowPopularOnEmpty { get; set; } = true;
}
