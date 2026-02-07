using System;
using System.Collections.Generic;

namespace EmojiPicker.Fluent.Plugin;

/// <summary>
/// Fast in-memory search engine over the combined emoji/kaomoji/symbol dataset.
/// Supports keyword prefix matching, shortcode matching (:fire:), and Unicode
/// codepoint search (U+1F600).
/// </summary>
internal sealed class EmojiSearchEngine
{
    private readonly EmojiEntry[] _allEntries;

    public EmojiSearchEngine()
    {
        // Merge all three datasets into one flat array for fast iteration
        int emojiLen = EmojiData.All.Length;
        int kaomojiLen = KaomojiData.All.Length;
        int symbolLen = SymbolData.All.Length;
        _allEntries = new EmojiEntry[emojiLen + kaomojiLen + symbolLen];
        Array.Copy(EmojiData.All, 0, _allEntries, 0, emojiLen);
        Array.Copy(KaomojiData.All, 0, _allEntries, emojiLen, kaomojiLen);
        Array.Copy(SymbolData.All, 0, _allEntries, emojiLen + kaomojiLen, symbolLen);
    }

    /// <summary>
    /// Search all entries matching the query. Returns scored matches sorted by relevance.
    /// </summary>
    public List<(EmojiEntry Entry, double Score)> Search(
        string query, int maxResults,
        bool includeEmojis, bool includeKaomoji, bool includeSymbols)
    {
        if (string.IsNullOrWhiteSpace(query))
            return [];

        string lowerQuery = query.Trim().ToLowerInvariant();
        var results = new List<(EmojiEntry Entry, double Score)>();

        // Check for Unicode codepoint search (e.g. "U+1F600" or "1F600")
        bool isCodepointSearch = TryParseCodepoint(lowerQuery, out int codepoint);

        // Check for shortcode search (e.g. ":fire:" or ":fire")
        bool isShortcodeSearch = lowerQuery.StartsWith(':');
        string shortcodeQuery = isShortcodeSearch
            ? lowerQuery.Trim(':')
            : null;

        // Split multi-word queries for AND-matching
        string[] queryTokens = lowerQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < _allEntries.Length; i++)
        {
            EmojiEntry entry = _allEntries[i];

            // Category filter
            if (!ShouldInclude(entry, includeEmojis, includeKaomoji, includeSymbols))
                continue;

            double score = 0;

            // Codepoint match
            if (isCodepointSearch)
            {
                if (entry.Character.Length > 0 && char.ConvertToUtf32(entry.Character, 0) == codepoint)
                    score = 100;
                else
                    continue;
            }
            // Shortcode match
            else if (isShortcodeSearch && shortcodeQuery!.Length > 0)
            {
                score = ScoreShortcode(entry, shortcodeQuery);
                if (score <= 0) continue;
            }
            // Keyword/name matching
            else
            {
                score = ScoreEntry(entry, lowerQuery, queryTokens);
                if (score <= 0) continue;
            }

            results.Add((entry, score));
        }

        // Sort descending by score
        results.Sort((a, b) => b.Score.CompareTo(a.Score));

        if (results.Count > maxResults)
            results.RemoveRange(maxResults, results.Count - maxResults);

        return results;
    }

    /// <summary>
    /// Get popular/featured entries for empty-search (browsing mode).
    /// </summary>
    public List<EmojiEntry> GetPopular(int maxResults, bool includeEmojis, bool includeKaomoji, bool includeSymbols)
    {
        var results = new List<EmojiEntry>();
        for (int i = 0; i < _allEntries.Length && results.Count < maxResults; i++)
        {
            if (ShouldInclude(_allEntries[i], includeEmojis, includeKaomoji, includeSymbols))
                results.Add(_allEntries[i]);
        }
        return results;
    }

    private static bool ShouldInclude(EmojiEntry entry, bool emoji, bool kaomoji, bool symbols)
    {
        return entry.Category switch
        {
            "Kaomoji" => kaomoji,
            "Arrows" or "Math" or "Currency" or "Punctuation" or "Letters" or "Technical"
                or "Misc" or "Box" or "Super" or "Sub" or "Fractions" => symbols,
            _ => emoji // All emoji categories: Smileys, Hearts, Hands, Objects, People, Animals, Food, Nature, Travel, Activities, Flags
        };
    }

    private static double ScoreEntry(EmojiEntry entry, string lowerQuery, string[] queryTokens)
    {
        double score = 0;

        // Exact name match: highest score
        if (entry.LowerName == lowerQuery)
            return 50;

        // Name starts with query
        if (entry.LowerName.StartsWith(lowerQuery))
            score = Math.Max(score, 40);
        // Name contains query
        else if (entry.LowerName.Contains(lowerQuery))
            score = Math.Max(score, 25);

        // Character exact match (user typed the emoji itself)
        if (entry.Character == lowerQuery)
            return 60;

        // Keyword matching
        double keywordScore = ScoreKeywords(entry, lowerQuery, queryTokens);
        score = Math.Max(score, keywordScore);

        // Multi-word AND matching boost: if all tokens hit, extra score
        if (queryTokens.Length > 1)
        {
            double multiScore = ScoreMultiToken(entry, queryTokens);
            score = Math.Max(score, multiScore);
        }

        return score;
    }

    private static double ScoreKeywords(EmojiEntry entry, string query, string[] tokens)
    {
        double best = 0;
        for (int k = 0; k < entry.LowerKeywords.Length; k++)
        {
            string kw = entry.LowerKeywords[k];
            if (kw == query)
                best = Math.Max(best, 35);
            else if (kw.StartsWith(query))
                best = Math.Max(best, 30);
            else if (kw.Contains(query))
                best = Math.Max(best, 15);

            // Also try each single token for partial matching
            if (tokens.Length == 1) continue;
            for (int t = 0; t < tokens.Length; t++)
            {
                if (kw.StartsWith(tokens[t]))
                    best = Math.Max(best, 10);
                else if (kw.Contains(tokens[t]))
                    best = Math.Max(best, 5);
            }
        }
        return best;
    }

    private static double ScoreMultiToken(EmojiEntry entry, string[] tokens)
    {
        // All tokens must match somewhere (name or keywords)
        int matched = 0;
        for (int t = 0; t < tokens.Length; t++)
        {
            string token = tokens[t];
            bool found = entry.LowerName.Contains(token);
            if (!found)
            {
                for (int k = 0; k < entry.LowerKeywords.Length; k++)
                {
                    if (entry.LowerKeywords[k].Contains(token))
                    {
                        found = true;
                        break;
                    }
                }
            }
            if (found) matched++;
        }

        if (matched == tokens.Length)
            return 20 + matched * 2; // Bonus for all tokens matching
        return 0;
    }

    private static double ScoreShortcode(EmojiEntry entry, string shortcode)
    {
        // Look for shortcode-style keywords (e.g., ":fire:" maps to keyword ":fire:")
        for (int k = 0; k < entry.LowerKeywords.Length; k++)
        {
            string kw = entry.LowerKeywords[k];
            if (!kw.StartsWith(':')) continue;

            string stripped = kw.Trim(':');
            if (stripped == shortcode)
                return 50;
            if (stripped.StartsWith(shortcode))
                return 35;
            if (stripped.Contains(shortcode))
                return 20;
        }

        // Also match against name slug
        string nameSlug = entry.LowerName.Replace(' ', '_').Replace("-", "");
        if (nameSlug == shortcode)
            return 45;
        if (nameSlug.StartsWith(shortcode))
            return 30;
        if (nameSlug.Contains(shortcode))
            return 15;

        return 0;
    }

    private static bool TryParseCodepoint(string query, out int codepoint)
    {
        codepoint = 0;
        string hex;
        if (query.StartsWith("u+") && query.Length > 2)
            hex = query[2..];
        else if (query.StartsWith("0x") && query.Length > 2)
            hex = query[2..];
        else if (query.Length >= 4 && query.Length <= 6 && IsAllHex(query))
            hex = query;
        else
            return false;

        return int.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out codepoint)
               && codepoint is >= 0x80 and <= 0x10FFFF;
    }

    private static bool IsAllHex(string s)
    {
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f')))
                return false;
        }
        return true;
    }
}
