using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Blast.API.Search.SearchOperations;
using Blast.Core;
using Blast.Core.Interfaces;
using Blast.Core.Objects;
using Blast.Core.Results;

namespace EmojiPicker.Fluent.Plugin;

/// <summary>
/// Fluent Search plugin that provides instant emoji, kaomoji, and special symbol
/// search with copy-to-clipboard. Differentiators over Win+. picker:
/// - Deep keyword/emotion/slang search
/// - Shortcode search (:fire:, :thumbsup:)
/// - Unicode codepoint search (U+1F600)
/// - Kaomoji (Japanese text emoticons)
/// - Special symbols: math, arrows, currency, diacritics, box drawing, fractions
/// - Multiple search tags for category browsing
/// </summary>
public sealed class EmojiPickerSearchApp : ISearchApplication
{
    private const string SearchAppName = "Emoji & Symbol Picker";
    private const string MainTag = "emoji";
    private const string KaomojiTag = "kaomoji";
    private const string SymbolTag = "symbol";

    private readonly ObservableCollection<ISearchOperation> _supportedOperations;
    private readonly List<SearchTag> _defaultTags;
    private readonly SearchApplicationInfo _applicationInfo;
    private readonly EmojiPickerSettingsPage _settingsPage; // null in headless/test context
    private EmojiSearchEngine _searchEngine;

    /// <summary>
    /// Cached reflection probe for SearchRequest.SearchTags (not in older NuGet).
    /// </summary>
    private static bool? s_searchTagsSupported;
    private static PropertyInfo s_searchTagsProp;

    public EmojiPickerSearchApp()
    {
        _supportedOperations =
        [
            new CopySearchOperationSelfRun("Copy to Clipboard"),
            new PasteSearchOperationSelfRun("Copy & Paste")
        ];

        _defaultTags =
        [
            new SearchTag
            {
                Name = MainTag,
                Description = "search emojis, kaomoji, and symbols",
                IconGlyph = "\uE76E"
            },
            new SearchTag
            {
                Name = KaomojiTag,
                Description = "search kaomoji text emoticons",
                IconGlyph = "\uE8D4"
            },
            new SearchTag
            {
                Name = SymbolTag,
                Description = "search math, arrows, currency, and special symbols",
                IconGlyph = "\uE8EF"
            }
        ];

        _applicationInfo = new SearchApplicationInfo(
            SearchAppName,
            "Search and copy emojis, kaomoji, special symbols, math operators, arrows, and currency signs by keyword",
            _supportedOperations)
        {
            SearchTagOnly = true,
            MinimumSearchLength = 0,
            MinimumTagSearchLength = 0,
            SearchEmptyTextEmptyTag = false,
            IsProcessSearchEnabled = false,
            IsProcessSearchOffline = false,
            SearchAllTime = ApplicationSearchTime.Fast,
            ApplicationIconGlyph = "\uE76E",
            DefaultSearchTags = _defaultTags
        };

        // SearchApplicationSettingsPage requires Fluent Search host runtime
        // (HotkeyManager, FluentResources). Gracefully degrade in test/headless context.
        try
        {
            _settingsPage = new EmojiPickerSettingsPage(_applicationInfo);
            _applicationInfo.SettingsPage = _settingsPage;
        }
        catch
        {
            // Headless context — settings page stays null, search uses defaults
        }
    }

    public ValueTask LoadSearchApplicationAsync()
    {
        // Build the search engine lazily on first load
        _searchEngine = new EmojiSearchEngine();
        return ValueTask.CompletedTask;
    }

    public SearchApplicationInfo GetApplicationInfo() => _applicationInfo;

    public async IAsyncEnumerable<ISearchResult> SearchAsync(
        SearchRequest searchRequest,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested || searchRequest.SearchType == SearchType.SearchProcess)
            yield break;

        // Support multiple search tags (e.g. "emoji" + "symbol" together).
        // SearchTags may not exist in older NuGet versions, so probe via reflection.
        string[] tags = GetSearchTags(searchRequest);

        bool isMainTag = false, isKaomojiTag = false, isSymbolTag = false;
        foreach (string t in tags)
        {
            if (string.Equals(t, MainTag, StringComparison.OrdinalIgnoreCase)) isMainTag = true;
            else if (string.Equals(t, KaomojiTag, StringComparison.OrdinalIgnoreCase)) isKaomojiTag = true;
            else if (string.Equals(t, SymbolTag, StringComparison.OrdinalIgnoreCase)) isSymbolTag = true;
        }

        if (!isMainTag && !isKaomojiTag && !isSymbolTag)
            yield break;

        // OR-combine categories from all active tags (null-safe for headless context)
        bool includeEmojis = isMainTag && (_settingsPage?.IncludeEmojis ?? true);
        bool includeKaomoji = isKaomojiTag || (isMainTag && (_settingsPage?.IncludeKaomoji ?? true));
        bool includeSymbols = isSymbolTag || (isMainTag && (_settingsPage?.IncludeSymbols ?? true));

        // Ensure search engine is initialized
        _searchEngine ??= new EmojiSearchEngine();

        string searchedText = searchRequest.DisplayedSearchText?.Trim() ?? string.Empty;
        int maxResults = 30;

        if (searchedText.Length == 0)
        {
            // Empty search: show popular entries if enabled
            if (!(_settingsPage?.ShowPopularOnEmpty ?? true))
                yield break;

            List<EmojiEntry> popular = _searchEngine.GetPopular(maxResults, includeEmojis, includeKaomoji, includeSymbols);
            double score = 10.0;
            foreach (EmojiEntry entry in popular)
            {
                if (cancellationToken.IsCancellationRequested)
                    yield break;

                yield return CreateResult(entry, searchedText, score);
                score -= 0.01;
            }
            yield break;
        }

        // Perform search
        List<(EmojiEntry Entry, double Score)> matches = _searchEngine.Search(
            searchedText, maxResults, includeEmojis, includeKaomoji, includeSymbols);

        foreach ((EmojiEntry entry, double engineScore) in matches)
        {
            if (cancellationToken.IsCancellationRequested)
                yield break;

            // Map engine score (0-100) to Fluent Search score (0-10)
            double fsScore = engineScore / 10.0;
            yield return CreateResult(entry, searchedText, fsScore);
        }
    }

    public ValueTask<IHandleResult> HandleSearchResult(ISearchResult searchResult)
    {
        return ValueTask.FromResult<IHandleResult>(new HandleResult(true, false));
    }

    /// <summary>
    /// Reads the multi-tag array from SearchRequest.SearchTags if available (nightly/future),
    /// otherwise falls back to the legacy SearchedTag single value.
    /// </summary>
    private static string[] GetSearchTags(SearchRequest request)
    {
        if (s_searchTagsSupported != false)
        {
            try
            {
                if (s_searchTagsSupported == true)
                {
                    if (s_searchTagsProp!.GetValue(request) is string[] arr && arr.Length > 0)
                        return arr;
                }
                else
                {
                    // First probe
                    PropertyInfo prop = typeof(SearchRequest).GetProperty(
                        "SearchTags", BindingFlags.Public | BindingFlags.Instance);
                    if (prop is { CanRead: true } && prop.PropertyType == typeof(string[]))
                    {
                        s_searchTagsProp = prop;
                        s_searchTagsSupported = true;
                        if (prop.GetValue(request) is string[] arr && arr.Length > 0)
                            return arr;
                    }
                    else
                    {
                        s_searchTagsSupported = false;
                    }
                }
            }
            catch
            {
                s_searchTagsSupported = false;
            }
        }

        // Fallback: legacy single tag
        string single = request.SearchedTag;
        return string.IsNullOrEmpty(single) ? [] : [single];
    }

    private EmojiPickerSearchResult CreateResult(EmojiEntry entry, string searchedText, double score)
    {
        return new EmojiPickerSearchResult(
            searchAppName: SearchAppName,
            character: entry.Character,
            name: entry.Name,
            category: entry.Category,
            searchedText: searchedText,
            score: score,
            supportedOperations: _supportedOperations,
            tags: _defaultTags);
    }
}
