using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Blast.Core;
using Blast.Core.Interfaces;
using Blast.Core.Objects;
using Xunit;

namespace EmojiPicker.Fluent.Plugin.Tests;

public sealed class PluginContractTests
{
    [Fact]
    public void SearchApp_implements_ISearchApplication_with_parameterless_ctor()
    {
        Type appType = typeof(EmojiPickerSearchApp);
        Assert.True(typeof(ISearchApplication).IsAssignableFrom(appType));
        Assert.NotNull(appType.GetConstructor(Type.EmptyTypes));
    }

    [Fact]
    public async Task SearchAsync_returns_emoji_results_for_keyword()
    {
        var app = new EmojiPickerSearchApp();
        await app.LoadSearchApplicationAsync();
        SearchApplicationInfo appInfo = app.GetApplicationInfo();

        Assert.NotNull(appInfo);
        Assert.NotNull(appInfo.DefaultSearchTags);
        Assert.NotEmpty(appInfo.DefaultSearchTags);

        string tag = appInfo.DefaultSearchTags.First().Name;
        var request = new SearchRequest("fire", tag, SearchType.SearchAll);

        bool yielded = false;
        await foreach (ISearchResult result in app.SearchAsync(request, CancellationToken.None))
        {
            yielded = true;
            Assert.NotNull(result);
            Assert.NotNull(result.ResultName);
            break;
        }

        Assert.True(yielded, "Expected at least one result for 'fire'");
    }

    [Fact]
    public async Task SearchAsync_returns_kaomoji_results_for_kaomoji_tag()
    {
        var app = new EmojiPickerSearchApp();
        await app.LoadSearchApplicationAsync();

        var request = new SearchRequest("happy", "kaomoji", SearchType.SearchAll);

        bool yielded = false;
        await foreach (ISearchResult result in app.SearchAsync(request, CancellationToken.None))
        {
            yielded = true;
            Assert.NotNull(result);
            break;
        }

        Assert.True(yielded, "Expected kaomoji results for 'happy'");
    }

    [Fact]
    public async Task SearchAsync_returns_symbol_results_for_symbol_tag()
    {
        var app = new EmojiPickerSearchApp();
        await app.LoadSearchApplicationAsync();

        var request = new SearchRequest("arrow", "symbol", SearchType.SearchAll);

        bool yielded = false;
        await foreach (ISearchResult result in app.SearchAsync(request, CancellationToken.None))
        {
            yielded = true;
            Assert.NotNull(result);
            break;
        }

        Assert.True(yielded, "Expected symbol results for 'arrow'");
    }

    [Fact]
    public async Task SearchAsync_returns_no_results_for_unrelated_tag()
    {
        var app = new EmojiPickerSearchApp();
        await app.LoadSearchApplicationAsync();
        var request = new SearchRequest("fire", "not-the-plugin-tag", SearchType.SearchAll);

        bool yielded = false;
        await foreach (ISearchResult _ in app.SearchAsync(request, CancellationToken.None))
        {
            yielded = true;
            break;
        }

        Assert.False(yielded);
    }

    [Fact]
    public async Task SearchAsync_returns_results_for_shortcode_search()
    {
        var app = new EmojiPickerSearchApp();
        await app.LoadSearchApplicationAsync();

        string tag = app.GetApplicationInfo().DefaultSearchTags.First().Name;
        var request = new SearchRequest(":fire:", tag, SearchType.SearchAll);

        bool yielded = false;
        await foreach (ISearchResult result in app.SearchAsync(request, CancellationToken.None))
        {
            yielded = true;
            Assert.NotNull(result);
            break;
        }

        Assert.True(yielded, "Expected results for shortcode ':fire:'");
    }

    [Fact]
    public async Task SearchAsync_empty_search_returns_popular_when_enabled()
    {
        var app = new EmojiPickerSearchApp();
        await app.LoadSearchApplicationAsync();

        string tag = app.GetApplicationInfo().DefaultSearchTags.First().Name;
        var request = new SearchRequest("", tag, SearchType.SearchAll);

        bool yielded = false;
        await foreach (ISearchResult result in app.SearchAsync(request, CancellationToken.None))
        {
            yielded = true;
            Assert.NotNull(result);
            break;
        }

        Assert.True(yielded, "Expected popular results on empty search");
    }

    [Fact]
    public void SearchApp_wires_settings_page_when_host_available()
    {
        // SearchApplicationSettingsPage requires Fluent Search host runtime.
        // In test context it may be null (graceful degradation).
        var app = new EmojiPickerSearchApp();
        SearchApplicationInfo appInfo = app.GetApplicationInfo();

        // If settings page was created, it must be the correct type
        if (appInfo.SettingsPage != null)
            Assert.IsType<EmojiPickerSettingsPage>(appInfo.SettingsPage);
    }

    [Fact]
    public async Task SearchAsync_honors_cancellation()
    {
        var app = new EmojiPickerSearchApp();
        await app.LoadSearchApplicationAsync();

        string tag = app.GetApplicationInfo().DefaultSearchTags.First().Name;
        var cts = new CancellationTokenSource();
        cts.Cancel();

        var request = new SearchRequest("happy", tag, SearchType.SearchAll);

        int count = 0;
        await foreach (ISearchResult _ in app.SearchAsync(request, cts.Token))
        {
            count++;
        }

        Assert.Equal(0, count);
    }
}
