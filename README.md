# Emoji & Symbol Picker — Fluent Search Plugin

Search and instantly copy emojis, kaomoji, and special symbols from Fluent Search.

## Features

- **600+ entries** across emojis, kaomoji, and special symbols
- **Deep keyword search** — find emojis by emotion, slang, or description (e.g. "laugh", "thumbsup", "love")
- **Shortcode search** — type `:fire:` or `:thumbsup:` like on Slack/Discord
- **Unicode codepoint search** — type `U+1F600` to find a specific character
- **Kaomoji** — Japanese text emoticons like `(◕‿◕)`, `( ͡° ͜ʖ ͡°)`, `¯\_(ツ)_/¯`
- **Special symbols** — math (∑, π, √, ∞), arrows (→, ⇒), currency ($, €, £, ₿), fractions (½, ¾), accented letters (é, ñ, ü), box drawing, superscripts/subscripts, and more
- **Three search tags** for focused browsing:
  - `emoji` — all categories
  - `kaomoji` — text emoticons only
  - `symbol` — math, arrows, currency, and technical symbols
- **Configurable** — toggle categories on/off, adjust max results
- **Copy to clipboard** with a single Enter or Ctrl+C

## Search Tags

| Tag | What it searches |
|---|---|
| `emoji` | All emojis, kaomoji, and symbols (respects category settings) |
| `kaomoji` | Kaomoji text emoticons only |
| `symbol` | Math operators, arrows, currency, accented letters, box drawing, fractions |

## Settings

| Setting | Default | Description |
|---|---|---|
| Maximum results | 30 | How many results to show per search |
| Include emojis | On | Show emoji results |
| Include kaomoji | On | Show kaomoji text emoticons |
| Include symbols | On | Show special symbols |
| Show popular on empty | On | Show popular entries when tag is used without text |

## Metadata

- **Plugin Name**: EmojiPicker
- **Display Name**: Emoji & Symbol Picker
- **Publisher**: Adir Hecht
- **Search Tags**: emoji, kaomoji, symbol

## Local Development

```bash
dotnet build "EmojiPicker.Fluent.Plugin.sln" -c Debug
dotnet test "EmojiPicker.Fluent.Plugin.sln" -c Debug
```
