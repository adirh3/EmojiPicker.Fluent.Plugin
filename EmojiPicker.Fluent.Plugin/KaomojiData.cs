namespace EmojiPicker.Fluent.Plugin;

/// <summary>
/// Kaomoji (Japanese text emoticons) – a major differentiator over Win+. picker.
/// Rich keyword coverage for emotion-based search.
/// </summary>
internal static class KaomojiData
{
    internal static readonly EmojiEntry[] All = BuildEntries();

    private static EmojiEntry[] BuildEntries()
    {
        return
        [
            // ── Happy / Joy ──
            K("(◕‿◕)", "Happy Face", "happy", "smile", "joy", "cute"),
            K("(ᵔᴥᵔ)", "Cute Happy", "happy", "cute", "adorable", "bear"),
            K("(◠‿◠)", "Gentle Smile", "happy", "smile", "gentle", "content"),
            K("(☆▽☆)", "Starry Eyes", "wow", "amazed", "star", "excited"),
            K("(✧ω✧)", "Sparkle Eyes", "excited", "sparkle", "happy", "wow"),
            K("(｡◕‿◕｡)", "Bright Happy", "happy", "bright", "joy"),
            K("(*^▽^*)", "Very Happy", "happy", "excited", "joy", "yay"),
            K("(●´ω｀●)", "Blushing Happy", "blush", "happy", "shy", "cute"),
            K("＼(＾O＾)／", "Celebrating", "celebrate", "happy", "yay", "hooray", "cheer"),
            K("(ﾉ◕ヮ◕)ﾉ*:・ﾟ✧", "Sparkle Throw", "sparkle", "magic", "celebrate", "yay", "party"),
            K("ヽ(>∀<☆)ノ", "Super Excited", "excited", "happy", "yay", "party"),
            K("(ノ´ヮ`)ノ*: ・゚✧", "Throwing Sparkles", "sparkle", "magic", "happy", "celebrate"),
            K("(づ｡◕‿‿◕｡)づ", "Giving Hug", "hug", "love", "cute", "embrace"),
            K("(⌒‿⌒)", "Warm Smile", "smile", "warm", "happy", "friendly"),
            K("٩(◕‿◕｡)۶", "Dancing Happy", "happy", "dance", "celebrate", "yay"),
            K("(ᗒᗨᗕ)", "Grinning", "grin", "happy", "laugh"),

            // ── Love / Affection ──
            K("(♥ω♥*)", "Love Eyes", "love", "heart", "crush", "adore"),
            K("(´∀｀)♡", "Love Smile", "love", "smile", "happy", "heart"),
            K("(◕‿◕)♡", "Heart Face", "love", "heart", "cute", "affection"),
            K("♡(◡‿◡)", "Content Love", "love", "peaceful", "heart", "content"),
            K("(人´∀`)", "Grateful Love", "grateful", "thank you", "love", "happy"),
            K("(｡♥‿♥｡)", "Heart Eyes", "love", "heart eyes", "crush", "cute"),
            K("(◍•ᴗ•◍)❤", "Cute Love", "cute", "love", "heart", "adorable"),
            K("(´ε｀ )♡", "Kissy Face", "kiss", "love", "affection", "smooch"),
            K("(─‿‿─)♡", "Peaceful Love", "love", "peaceful", "content", "relaxed"),
            K("(✿ ♥‿♥)", "Flower Love", "love", "flower", "romantic", "pretty"),

            // ── Sad / Crying ──
            K("(╥_╥)", "Crying", "cry", "sad", "tears", "upset"),
            K("(T_T)", "Tears", "cry", "sad", "tears", "upset"),
            K("(ಥ_ಥ)", "Sobbing", "cry", "sob", "sad", "devastated"),
            K("(；´Д｀)", "Distressed", "distressed", "sad", "worried", "upset"),
            K("(｡•́︿•̀｡)", "Sad Face", "sad", "disappointed", "down", "unhappy"),
            K("(´;ω;`)", "Teary Sad", "sad", "cry", "tears", "emotional"),
            K("(இ﹏இ`｡)", "Deeply Sad", "sad", "cry", "devastated", "heartbroken"),
            K("(╯︵╰,)", "Downcast", "sad", "down", "disappointed", "unhappy"),
            K("( ˃̣̣̥ω˂̣̣̥ )", "Weeping", "cry", "weep", "sad", "tears"),
            K("(ᗒᗣᗕ)՞", "Upset Face", "upset", "sad", "frustrated"),

            // ── Angry ──
            K("(╯°□°)╯︵ ┻━┻", "Table Flip", "angry", "rage", "flip", "table flip", "mad", "furious"),
            K("┬──┬ ノ( ゜-゜ノ)", "Table Unflip", "calm", "fix", "unflip", "restore", "patient"),
            K("(ง'̀-'́)ง", "Fight Me", "fight", "angry", "fists", "boxing", "bring it"),
            K("(¬_¬)", "Side Eye", "annoyed", "suspicious", "side eye", "judging"),
            K("(ಠ_ಠ)", "Disapproval", "disapproval", "stare", "disappointed", "judge", "look of disapproval"),
            K("(ᗒᗩᗕ)", "Angry Face", "angry", "upset", "mad"),
            K("(╬ Ò﹏Ó)", "Very Angry", "angry", "furious", "rage", "mad"),
            K("( ≧Д≦)", "Frustrated", "frustrated", "angry", "annoyed", "grr"),
            K("(‡▼益▼)", "Menacing", "angry", "evil", "menacing", "threatening"),

            // ── Surprised / Shocked ──
            K("(⊙_⊙)", "Surprised", "surprise", "shock", "wow", "what"),
            K("Σ(°△°|||)", "Shocked", "shock", "surprised", "omg", "what"),
            K("(°ロ°) !", "Startled", "startled", "surprise", "shock", "oh no"),
            K("(ﾟДﾟ)", "Jaw Drop", "shock", "jaw drop", "what", "omg"),
            K("( •_•)", "Blank Stare", "stare", "blank", "neutral", "really"),
            K("(⊙﹏⊙)", "Worried Surprise", "surprise", "worried", "nervous", "anxious"),

            // ── Confused / Thinking ──
            K("(・・?)", "Confused", "confused", "question", "what", "huh"),
            K("(◎_◎;)", "Bewildered", "confused", "bewildered", "lost", "what"),
            K("¯\\_(ツ)_/¯", "Shrug", "shrug", "idk", "whatever", "dunno", "don't know"),
            K("(⊙_☉)", "Perplexed", "confused", "perplexed", "weird", "odd"),
            K("(´-ω-`)", "Thinking", "think", "thinking", "hmm", "ponder"),
            K("(¬‿¬)", "Suspicious Smile", "suspicious", "sneaky", "sly", "hmm"),

            // ── Cute / Playful ──
            K("(◕ᴗ◕✿)", "Flower Girl", "cute", "flower", "girl", "pretty"),
            K("(≧◡≦)", "Cute Smile", "cute", "happy", "adorable", "kawaii"),
            K("(=^-ω-^=)", "Cat Face", "cat", "kitty", "cute", "meow", "neko"),
            K("(=^・ω・^=)", "Curious Cat", "cat", "curious", "cute", "meow"),
            K("ʕ•ᴥ•ʔ", "Bear Face", "bear", "cute", "animal", "teddy"),
            K("ʕ ᵔᴥᵔ ʔ", "Happy Bear", "bear", "happy", "cute", "adorable"),
            K("(・ω・)", "Simple Cute", "cute", "simple", "kawaii"),
            K("(^・^)", "Cat Smile", "cat", "smile", "cute"),
            K("(⁀ᗢ⁀)", "Round Face", "cute", "round", "happy"),
            K("(ᵔᴥᵔ)", "Cute Animal", "cute", "animal", "adorable"),
            K("ε(´סּ︵סּ`)з", "Angel Wings", "angel", "wings", "cute", "innocent"),
            K("(✿◠‿◠)", "Flower Smile", "flower", "cute", "happy", "pretty"),

            // ── Nervous / Embarrassed ──
            K("(⁄ ⁄>⁄ ▽ ⁄<⁄ ⁄)", "Blushing", "blush", "embarrassed", "shy", "nervous"),
            K("(*/ω＼*)", "Hiding", "shy", "embarrassed", "hide", "blush"),
            K("(￣ω￣;)", "Nervous Smile", "nervous", "awkward", "sweat", "hehe"),
            K("(ノAヽ)", "Embarrassed Hide", "embarrassed", "hide", "ashamed"),
            K("(⌒_⌒;)", "Sweat Smile", "nervous", "sweat", "awkward", "haha"),
            K("(/ω\\)", "Hiding Face", "shy", "hide", "embarrassed", "peek"),

            // ── Cool / Confident ──
            K("( •̀ᴗ•́ )و ̑̑", "Determined", "determined", "yes", "confident", "let's go", "power"),
            K("(•̀ᴗ•́)و", "Fist Pump", "yes", "determined", "confident", "victory"),
            K("(▀̿Ĺ̯▀̿ ̿)", "Deal With It", "cool", "sunglasses", "deal with it", "boss"),
            K("ᕦ(ò_óˇ)ᕤ", "Flexing", "strong", "flex", "muscle", "power", "gym"),
            K("(☞ﾟヮﾟ)☞", "Finger Guns", "finger guns", "cool", "hey", "pointing"),
            K("☜(ﾟヮﾟ☜)", "Finger Guns Left", "finger guns", "cool", "hey"),
            K("(⌐■_■)", "Sunglasses", "cool", "sunglasses", "chill", "deal with it"),

            // ── Music / Dance ──
            K("♪(´ε` )", "Whistling", "music", "whistle", "happy", "tune"),
            K("ヾ(⌐■_■)ノ♪", "Dance Music", "dance", "music", "party", "cool"),
            K("♪♪♪", "Music Notes", "music", "notes", "song", "melody"),
            K("┌(★ω★)┘", "Dancing", "dance", "happy", "party", "celebrate"),
            K("(〜￣△￣)〜", "Grooving", "dance", "groove", "chill", "vibe"),
            K("〜(￣△￣〜)", "Swaying", "dance", "sway", "chill", "relax"),

            // ── Sleep / Tired ──
            K("(－ω－) zzZ", "Sleeping", "sleep", "zzz", "tired", "nap", "goodnight"),
            K("(-_-) zzZ", "Sleepy", "sleep", "tired", "zzz", "bored"),
            K("(≡ε≡;)", "Exhausted", "tired", "exhausted", "sleepy"),
            K("(∪｡∪)｡zzZ", "Deep Sleep", "sleep", "deep", "tired", "nap"),

            // ── Text Faces / Lenny / Meme ──
            K("( ͡° ͜ʖ ͡°)", "Lenny Face", "lenny", "meme", "smirk", "suggestive", "face"),
            K("( ͡~ ͜ʖ ͡°)", "Winking Lenny", "lenny", "wink", "meme", "suggestive"),
            K("ᕕ( ᐛ )ᕗ", "Happy Walk", "happy", "walk", "skip", "jolly"),
            K("(ʘ‿ʘ)", "Intense Stare", "stare", "intense", "creepy", "watching"),
            K("(⊙ω⊙)", "Wide Eyes", "surprised", "wide eyes", "alert"),
            K("(OwO)", "OwO Face", "owo", "cute", "what", "notice", "furry"),
            K("(UwU)", "UwU Face", "uwu", "cute", "soft", "warm"),
            K("ಠ‿ಠ", "Knowing Smile", "knowing", "smile", "smug", "satisfied"),
            K("(☞ ͡° ͜ʖ ͡°)☞", "Lenny Finger Guns", "lenny", "finger guns", "meme"),
            K("ʕ •ᴥ•ʔ", "Bear", "bear", "cute", "animal"),

            // ── Disapproval / Judging ──
            K("(눈_눈)", "Korean Disapproval", "disapproval", "stare", "judge", "unimpressed"),
            K("(ㆆ_ㆆ)", "Staring", "stare", "judge", "watching", "unimpressed"),
            K("(-_-)", "Unimpressed", "unimpressed", "bored", "meh", "whatever"),
            K("(￣ヘ￣)", "Hmph", "hmph", "annoyed", "unimpressed", "grumpy"),

            // ── Misc / Actions ──
            K("( ˘▽˘)っ♨", "Serving Tea", "tea", "serve", "warm", "drink"),
            K("(っ˘ω˘ς )", "Cozy", "cozy", "warm", "comfortable", "snuggle"),
            K("(ﾉ´ з `)ノ", "Blowing Kiss", "kiss", "blow", "love", "affection"),
            K("(⊃｡•́‿•̀｡)⊃", "Come Here Hug", "hug", "come here", "embrace", "comfort"),
            K("(^_^)b", "Thumbs Up", "thumbs up", "good", "approve", "ok", "nice"),
            K("(^_^)/", "Waving", "wave", "hello", "hi", "bye", "greeting"),
            K("m(_ _)m", "Bowing", "bow", "sorry", "apology", "please", "respect"),
            K("(；一_一)", "Speechless", "speechless", "done", "over it", "exhausted"),
            K("o(>ω<)o", "Excited Jump", "excited", "jump", "yay", "happy"),
            K("(ノ°∀°)ノ⌒·*:·✧", "Throwing Stars", "throw", "stars", "magic", "sparkle"),
        ];
    }

    private static EmojiEntry K(string character, string name, params string[] keywords)
        => new(character, name, "Kaomoji", keywords);
}
