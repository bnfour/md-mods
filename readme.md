Unofficial quality of life modifications for the PC version of the hit video game Muse Dash using MelonLoader.

# Disclaimers

>[!WARNING]
>Just like the game itself, some images in this repo contain flashing lights and/or fast-moving objects. Viewer discretion is advised.

>[!IMPORTANT]
>These mods are unofficial and are not associated with, related to, and/or endorsed by peropero, hasuhasu, and/or XD.

>[!CAUTION]
>USE AT YOUR OWN RISK. NO WARRANTIES.

>[!TIP]
>Please read [FAQ](#frequently-asked-questions) and have a look at [known issues](https://github.com/bnfour/md-mods/issues).

# Mod list
This repo currently contains the following mods. They can be used in any combination.

- [Scoreboard characters](#scoreboard-characters) — shows character/elfin info on the scoreboard
- [True rank](#true-rank) — changes "999+" in the scoreboard to an actual rank
- [Album scroll](#album-scroll) — enables to scroll through current album using Shift keys
- [Song info](#song-info) — shows song's BPM and duration
- [Rank preview](#rank-preview) — shows achieved rank on the stats screen
- [Fever switch](#fever-switch) — turns the random character and elfin mode switch to auto/manual fever switch
- [Color score status](#color-score-status) — changes the color of the score text depending on performance
- [Softer background dim](#softer-background-dim) — replaces "turn the background black" effect with an eye-friendly alternative
- [UI tweaks](#ui-tweaks) — tweaks the UI in various small ways

## Scoreboard characters
Mod file: `ScoreboardCharacters.dll`, also requires `libSkiaSharp.dll` and `SkiaSharp.dll` in `UserLibs`

This mod adds buttons to show character and elfin used to the in-game scoreboard:
![image simulated for variety, real scoreboards are pretty boring most of the time](readme-images/scoreboard-characters/scoreboard-characters-after.avif)

It will even scroll the selection screens for you.

As you can see, the character and elfin switch UI and random mode toggle are moved to the top of the scoreboard panel; current character and elfin text is replaced with an icon.

>[!TIP]
>This mod's UI relies on Play Combination Configurator being enabled. For best results, please turn it on in Options → Play settings → Play Combination Configuration.

### Image override (advanced)
If you don't like the provided default images on the buttons or the way they are scaled on your screen resolution, an override spritesheet can be provided to the mod to display.

<details>
<summary>Details</summary>

The overriding is designed to **not** apply any scaling to the images, and the sprites will be placed to the buttons as is.

#### Image preparation
A good way to start with an override is to use the default spritesheet for your resolution as a template. The defaults are located in [`ScoreboardCharacters/Resources`](ScoreboardCharacters/Resources) folder. There's also a bigger source and/or reference image in [`ScoreboardCharacters/etc`](ScoreboardCharacters/etc).

If there is no default image for your desired resolution, the source/reference can be scaled to form a template. The rest of this section describes the requirements the override image must meet; see ["Image override"](#image-override) for the way to enable the override image.

##### Sprite size
First, pick a size for individual sprites. It's best to use the size that matches the button size for your screen resolution. As a baseline, 〇×1080 resolution uses 40 px sprites. Scale this for your resolution.

For example, 2560×1440 screen size will work best with $40 \times \frac{1440}{1080} = 53$ px sprite size.

##### Spritesheet resolution
The spritesheet must have 8 sprites (5 characters, 3 elfins) per row — its width should be 8 times the width of a single sprite. The height must also be divisible by the sprite size, as the sprites are square.  
There should be enough rows to cover all existing characters and elfins; for now, an 8×8 grid will suffice, as shown by default spritesheets.

Continuing the example, the size of custom spritesheet for 2560×1440 should be:
- width: $8 \times 53 = 424$ px
- height: $8 \times 53 = 424$ px

##### Sprites placement
Use the [reference image](ScoreboardCharacters/etc/sprites.png) to place the sprites on the spritesheet. The sprites with numbers on them are placeholders for possible future updates, it's not mandatory to fill them in an override.

#### Image override
To apply the override, place your custom spritesheet as `scoreboard_characters_override.png` to `MuseDash_Data` directory of the game install. You'll see a warning in the console if its dimensions differ from expected values. If you don't see your custom images in the game and there's nothing in the console, double-check the file name and location.

</details>

## True rank
Mod file: `TrueAbove1kRank.dll`

This small mod changes mysterious "999+" text in your own scoreboard entry to your actual rank if it lies within 1000–2000 range:
| Before | After |
| --- | --- |
| ![simulated image](readme-images/true-rank/true-rank-before.webp) | ![no (you)s were harmed during production](readme-images/true-rank/true-rank-after.webp) |

>[!NOTE]
>The game servers only track top 2000 entries. If you score less, there's nothing this mod can do.

## Album scroll
Mod file: `AlbumScroll.dll`

This mod adds an option to quickly scroll to the next album in the song selection menu. Just hold <kbd>⇧ Shift</kbd> key while scrolling (<kbd>A</kbd>/<kbd>D</kbd>, <kbd>←</kbd>/<kbd>→</kbd>, mouse wheel, on-screen buttons — works with all of these). This will scroll to the closest song from a different album.

Here's a little demo of switching entire albums by single <kbd>⇧ Shift</kbd>+<kbd>←</kbd>/<kbd>→</kbd> taps:

https://github.com/user-attachments/assets/fed3c930-f7c5-402f-a342-b64a10bf0ac9

>[!TIP]
>It's best to use single taps to scroll albums.
>  
>This mod does not play well with "hold to scroll" feature. It might skip an album if a direction key is held long enough to trigger continuous scrolling mode.

## Song info
Mod file: `SongInfo.dll`, also requires `K4os.Compression.LZ4.dll` in `UserLibs`

This mod adds song's BPM and duration display to the song info screen. Multiple layouts available:

| Top right (symmetrical with level designer label) | Best record panel |
| :---: | :---: |
| **Default, no Scoreboard characters**<br/>![君に沼った!](readme-images/song-info/song-info-out-of-the-box.webp)<hr/>**"Classic" layout, Scoreboard characters required**<br/>![推しに決まった!!](readme-images/song-info/song-info-classic.webp) | ![こんなにビジュアルは強すぎる](readme-images/song-info/song-info-alternative.webp) |

- ↖️ "Default" one line layout in the top-right corner that does not clip with the vanilla character select UI.  
Okay to use whether Scoreboard characters mod is installed or not.
- ↙️ "Classic" two lines layout in the top-right corner, used to be the only option for earlier versions.  
**Overlaps** with the vanilla character select UI — requires installation of Scoreboard characters to move the UI out of the way.
- ➡️ "Alternative" two lines layout that moves the data to Best record panel, below the level statistics.  
Also okay to use whenever.

>[!NOTE]
>The song duration shown is approximate (defined as "the duration of the actual music file used") and does not include the "Music-Ready-Go!!" intro. The "Full combo" outro _seems_ to be included though.
>  
>BPM is taken straight from the game data as is.

### Configuration

The layout preference is stored in MelonLoader's default preferences file, `UserData/MelonPreferences.cfg` (relative to game's root directory). Launching the game with the mod installed should create the following section in the file:
```toml
[Bnfour_SongInfo]
# Sets the layout to use. "OneLine", "TwoLines", or "BestRecord". Classic two line layout requires Scoreboard characters to move the overlapping vanilla UI.
Layout = "OneLine"
```

Set the value of `Layout` to `"TwoLines"` (note the quotes) for the classic layout, or to `"BestRecord"` to move the data to the middle of the screen below the statistics. `"OneLine"` is the default.

### Cache (ab)use (advanced; also useless)
<details>
<summary>For technical reasons, it is possible to replace the song duration with an arbitrary string. Why though?</summary>

This mod uses an external file to store the lengths of the songs obtained locally from the game data. This happens when new songs are added to the game and the mod's built-in database becomes outdated. Usually, direct access to game data is avoided because it's a relatively slow operation that slightly lags the game. When it's done, the results are saved for reuse.

The file, `song_info_override.json`, is stored in `MuseDash_Data` directory of the game install. If there are no overrides to store, the file will not be present.

After a mod update, local overrides are automatically removed from the file if they match with the updated built-in data. The file itself is removed if no overrides remain.

However, the mod _currently_ does not remove overrides that do not match its own data. Therefore, it's possible to store arbitrary strings in there, and the mod will display these as "song duration".

The file itself is a simple string to string JSON dictionary:
- the key is a song's so called `uid`; a string in `{album id}-{song id}` format
- the value is the string to display; _supposed_ to be the song's length in `mm:ss` format

For instance, if the cache file contains:
```json
{
  "8-1": "O-oooooooooo AAAAE-A-A-I-A-U- JO-oooooooooooo AAE-O-A-A-U-U-A- E-eee-ee-eee AAAAE-A-E-I-E-A-JO-ooo-oo-oo-oo EEEEO-A-AAA-AAAA"
}
```
Then, data for Brain Power will look similar to this (newer versions of the game use different font):

![let the bass kick](readme-images/song-info/song-info-override-the-animation.avif)

Yes, the fields are set up for scrolling longer strings (technically, these are clones of the level designer string, so the heavy work was done by peropero — thanks I guess ¯\\\_(ツ)\_/¯).

To revert to the default display, just remove the entry from the overrides file, ot the file itself.

If `song_info_override.json` does not contain valid JSON in expected format, a warning will be displayed at startup. The file will get overwritten by mod if it encounters a song it doesn't have data for — it will be stored in the file.

</details>

## Rank preview
Mod file: `RankPreview.dll`

This mod adds a small textfield with a predicted* scoreboard rank to the song clear screen — next to the achieved score, so you don't have to go all the way back to the song info screen to check it:

![reasoning above is why i made this mod no cap](readme-images/rank-preview/highscore-preview.webp)

_*may not be totally accurate in certain circumstances_

>[!TIP]
>This mod is not very useful unless you consistently score top 100 worthy results seen on the in-game scoreboard.  
>All other ranks are reported simply as `#100+`, be it #101, #1999, or even a score of 0.

Please note the following:
- The score is compared to a _snapshot_ of the scoreboard visible on preparation panel _as it were before starting the song._  
- - In order for the mod to work, allow the scoreboard to load before starting the song. The mod will report `¯\_(ツ)_/¯` as a rank if the scoreboard state was not stored.
- - Any changes to the scoreboard in between storing its state and using it to predict a rank (in other words, while you're playing the song) will **not** be reflected and may lead to the predicted rank to be off.
- The mod simply compares achieved score with the scoreboard state.  
- - The predicted rank is the position the score would be placed, _if eligible_ (as in "you have not achieved a higher score before").
- - A higher personal best is **not** excluded, so the predicted rank in that case is more of "what rank would someone else get if this score were his best record?".

In addition, the mod may add a few `!` and/or `?` characters to the rank, depending on its "impressiveness" and "uncertainty" (numbers inclusive):
| level ╲ stat | Impressive? | Uncertain? |
| ---: | :---: | :---: |
| Default | ` `<br/>ranks 51–∞ | ` `<br/>91–100 scoreboard entries |
| Somewhat | `!`<br/>ranks 21–50 | `?`<br/>51–90 scoreboard entries |
| Yes | `!!`<br/>ranks 9–20 | `??`<br/>1–50 scoreboard entries |
| Very | `!!!`<br/>ranks 1–8<br/>(visible without scrolling) | `???`<br/>no scoreboard entries at all<br/>(or the scoreboards are broken again) |

Impressiveness is just an arbitrary categorization for the ranks for discern at glance.

Uncertainty is mostly relevant for newly released songs just after a game update. For instance, playing a just released song with no scoreboard entries yet will "predict" `#1!!!???` regardless of the score — others might have achieved higher scores at the same time, but there's no way for this mod to know until the scoreboard is refreshed.

>[!TIP]
>The estimated rank may be off regardless of reported certainty just after a game update release. As the scoreboard settles down, rank predictions will get more accurate.

## Fever switch
This mod turns the switch for the random character and elfin mode into a fever mode switch, allowing to quickly toggle between automatic and manual modes before starting the song:

| Before | After |
| :---: | :---: |
| ![no, i don't use these "binds"; bajs are not weebs Copesen](readme-images/fever-switch/xdd.webp) | ![EZ](readme-images/fever-switch/it-s-that-simple.webp) |

_(in these images, all other mods from the repo are also installed)_

Really convenient. Beats the quick access to the random mode all day every day (at least for me).

An <kbd>F</kbd> keybinding is added to the switch, and its hint is changed to reflect that. The original <kbd>U</kbd> also still works.

100% compatible with [Scoreboard characters](#scoreboard-characters); works by itself.

>[!NOTE]
>For technical reasons, the random character and elfin mode is completely unavailable while this mod is installed. (The random mode toggle value is used to manipulate the switch state as it's hardcoded to use that.)

### Display
Either of the fever modes — automatic and manual — can be treated as default, shown as turned off toggle. The difference is purely cosmetic:

| Default mode ╲ Toggle | Off | On |
| --- | :--- | ---: |
| Automatic<br/>_(default setting)_ | ![auto as default](readme-images/fever-switch/auto-off.webp) | ![manual as not default](readme-images/fever-switch/manual-on.webp) |
| Manual | ![manual as default](readme-images/fever-switch/manual-off.webp) | ![auto as not default](readme-images/fever-switch/auto-on.webp) |

The mode to be considered default can be set in mod's preferences.

### Configuration
The display setting is located in mod's preferences, which are stored in MelonLoader's default preferences file, `UserData/MelonPreferences.cfg` (relative to game's root directory). Launching the game with the mod installed should create the following section in the file:

```toml
[Bnfour_FeverSwitch]
# Treat automatic fever mode as default, shown as toggle turned off.
AutoIsDefault = true
```

Set the value to `false` to treat manual fever mode as default instead.

## Color score status
Mod file: `ColorScoreStatus.dll`

This mod offers a slightly more informative and subtle (?) alternative for the vanilla AP indicator. It colors the score text depending on performance level:
- while an All Perfect is maintained, the score is yellow, like a golden S grade;
- while a Full Combo (not AP) is maintained, the score is light gray, like a silver S grade;
- if there were misses, the score is red, like a red S grade.

Visual demo:

| UI skin | Vanilla for reference | All Perfect | Full Combo | Other |
| --- | --- | --- | --- | --- |
| Default | ![](readme-images/color-score-status/default-ref.webp) | ![](readme-images/color-score-status/default-ap.webp) | ![](readme-images/color-score-status/default-fc.webp) | ![](readme-images/color-score-status/default-yt.webp) |
| Groove Coaster | ![](readme-images/color-score-status/gc-ref.webp) | ![](readme-images/color-score-status/gc-ap.webp) | ![](readme-images/color-score-status/gc-fc.webp) | ![](readme-images/color-score-status/gc-yt.webp) |
| DJMAX | ![](readme-images/color-score-status/djmax-ref.webp) | ![](readme-images/color-score-status/djmax-ap.webp) | ![](readme-images/color-score-status/djmax-fc.webp) | ![](readme-images/color-score-status/djmax-yt.webp) |
| Arknights | ![](readme-images/color-score-status/arknights-ref.webp) | ![](readme-images/color-score-status/arknights-ap.webp) | ![](readme-images/color-score-status/arknights-fc.webp) | ![](readme-images/color-score-status/arknights-yt.webp) |

>[!NOTE]
>The score color only represents AP/FC/neither-of-those status, not the letter grade.

## Softer background dim
Mod file: `SofterBackgroundDim.dll`

>What? 0%? This is not an option, definitely not (shrug)  
>0% is like turning the light off! It will do harm to your eyes
>
> — peropero explains why the background brightness can be set to 40% at the lowest

>\*uses the "make the background completely black" effect a lot\*
>
> — also peropero

This small mod replaces the "make the background completely black" in-game effect with a "make the background dimmer" effect, apparently healthier to your eyes (shrug):

![it's really hard to perfectly sync two recordings; while i tried (source videos are 240 fps), only the background itself is frame prefect](readme-images/softer-background-dim/demo.avif)

>[!NOTE]
>Only the "make background black" effect is modified.  
>Somewhat similar "vignette" and "complete screen blackout" effects are not affected.

| "Black background"<br>affected | "Vignette"<br>not affected | "Complete blackout"<br>not affected |
| :---: | :---: | :---: |
| ![いますぐ輪廻](readme-images/softer-background-dim/supported-background.webp) | ![ドキドキわくわく](readme-images/softer-background-dim/unsupported-vignette.webp) | ![and i want it painted black — no, this is not a real screenshot; i'm not _that_ dedicated, for better or for worse](readme-images/softer-background-dim/unsupported-blackout.webp) |

### Configuration
The intensity of additional background dimming can be adjusted. Mod's preferences are stored in MelonLoader's default preferences file, `UserData/MelonPreferences.cfg` (relative to game's root directory). Launching the game with the mod installed should create the following section in the file:
```toml
[Bnfour_SofterBackgroundDim]
# Controls how much dimmer the effect background is. 0 is no dim at all, 1 is completely black.
Intensity = 0.5
```
`Intensity` accepts float values in 0–1 range:
- `0` is no dim at all — background stays as is, disabling the effect completely (not really recommended)
- any value in the range dims the background while the effect is active, for example:
- - the default value of `0.5` reduces background brightness in half
- - a value of `0.9` will reduce the brightness by a factor of 10
- `1` will make the background completely black, as without the mod (also not really recommended — the vanilla does it in a more performant way)

## UI tweaks
Mod file: `UITweaks.dll`

This mod is a collection of various cosmetic changes to the game UI that fix a particular "I can't unsee this (╯°□°)╯︵ ┻━┻" issue I noticed. They are bundled together only to keep the mod count manageable.

The following UI tweaks are currently available:
- [Wider album titles](#wider-album-titles) for song selection screen
- [Achievement icons sync](#achievement-icons-sync) for song info screen
- [HP and Fever bars animation sync](#hp-and-fever-bars-animation-sync) for in-game UI
- [Notice for automatic fever](#notice-for-automatic-fever) for in-game UI
- [Options menu text case](#options-menu-text-case)
- [Achievements header styling](#achievements-header-styling) for song info screen
- [Character and elfin select appearance animation](#character-and-elfin-select-appearance-animation) for song info screen
- [Tabular numbers](#tabular-numbers-in-scoreboard) for the scoreboard
- [Some text fixes](#text-fixes-for-groove-coaster) for the Groove Coaster collab album

Each feature can be toggled on and off independently of others.

### Wider album titles
This feature slightly widens the space for the album title on the song selection screen, so that notoriously long "MD-level Tactical Training Blu-ray" and even longer "Legendary Voyage, Mystic Treasure" fit:

| State | Illustration |
| --- | :---: |
| _(Context)_ | ![today i learned it's possible to set alignment in these tables](readme-images/ui-tweaks/album-title-context.webp)
| Before | ![ｾﾏｲ](readme-images/ui-tweaks/narrow-album-title.avif) |
| After | ![ ヒ ロ イ ](readme-images/ui-tweaks/wide-album-title.webp) |

>[!NOTE]
>This feature is intended to be used with English locale.

### Achievement icons sync
This feature synchronizes the spinning award achievement icons on song info screen. By default, these easily go out of sync:  
(achievements header modified by [another tweak](#achievements-header-styling))

Before:

https://github.com/user-attachments/assets/97dac033-f012-4264-988b-97a1e607c6ea

After:

https://github.com/user-attachments/assets/c8b6b49a-d14a-4d26-9170-2f16a3333731

The difference is clearly seen on last frames of both videos.

<details>
<summary>Why does it get out of sync in the first place?</summary>

The icons are reused between difficulty levels on this screen: the icon for the first achievement is shared between all three difficulty levels; the icon for the second achievement is shared between Hard and Master difficulty levels. By default, whenever the icon appears on the screen, its animation starts from beginning. Other icons may keep their animation state from another difficulty level.

This mod feature corrects this by matching the state of new icons to the state of previously active icons (if any) on difficulty level switches.

</details>

### HP and Fever bars animation sync
This feature syncs the "bubble flow" animation between HP and Fever bars (please excuse the compression):

| State | Illustration |
| :---: | --- |
| Before | ![i do apologize for the potato quality](readme-images/ui-tweaks/bars-vanilla.avif) |
| After | ![these things are really bitrate hoggers](readme-images/ui-tweaks/bars-mod.avif) |
| After<br/>(alt mode) | ![this is pretty much the default quality settings of my entire record-trim&crop-reencode pipeline, sorry](readme-images/ui-tweaks/bars-mod-alt.avif) |

>[!NOTE]
>This does not include the Touhou danmaku mode, as a different texture for ~~Fever~~ Spell bar is used.  
>In Bad Apple!!'s black-and-white mode the bubbles are invisible on the Fever bar, so the mod's effect is not noticeable.

#### Alternative mode
By default, Fever bar's texture is modified to match the default HP bar's one. If `SyncHpFeverAnimAlt` is set to `true`, the reverse will be done: HP bar's texture will be modified instead. This is purely cosmetic.

### Notice for automatic fever
This feature changes the "FEVER" UI text to "AUTO" if automatic fever mode is currently active:

| Manual fever | Automatic fever |
| --- | --- |
![i'm still wondering why this is an image instead of a text component](readme-images/ui-tweaks/fever-manual-default.webp) | ![i guess it makes sense for bad apple with the outlining, but it was added years later](readme-images/ui-tweaks/fever-auto-default.webp) |

>[!NOTE]
>Bad Apple!!'s black-and-white mode, which uses its own sprite, is also supported.

### Options menu text case
This small feature fixes some of the buttons ("Audio", "Streaming Mode", "Goods Store") not being all caps like the rest of the buttons there:
| Before | After |
| --- | --- |
| ![never liked the title case personally](readme-images/ui-tweaks/menu-text-not-all-caps.webp) | ![yay consistency](readme-images/ui-tweaks/menu-text-all-caps.webp) |

>[!NOTE]
>This feature is intended to be used with English locale.

### Achievements header styling
This feature fixes the style of `🏆 N/6` header to match the neighboring "Stage achievements" header, as older versions of Song info used to do:
| _(Context)_ | Before | After |
| --- | --- | --- |
| ![i still miss impact](readme-images/ui-tweaks/achievements-header-context.webp) | ![i did it first xdd](readme-images/ui-tweaks/achievements-header-before.webp) | ![fun fact: this is technically not a part of achievements panel at all, it kept its place in component hierarchy](readme-images/ui-tweaks/achievements-header-after.webp) |

<details>
<summary>It also adds appearance animations — slide in, fade in — for the counter to match the rest of achievements panel (⅛× playback speed animation, very choppy)</summary>

![not a gif wow](readme-images/ui-tweaks/achievements-header-animated.avif)

</details>

>[!NOTE]
>It's currently impossible to apply only style fix or animation, they are treated as one feature.

### Character and elfin select appearance animation
This small feature adds a quick fade in animation for the character and elfin select UI, which otherwise is just displayed while the rest of the panel animates.

<details>
<summary>Comparison (⅛× playback speed animations, very choppy)</summary>

| Before (vanilla version) | After (Scoreboard characters version)
| :---: | :---: |
| ![sticks out more than you think](readme-images/ui-tweaks/char-select-no-animation.avif) | ![it's subtle, but it's there](readme-images/ui-tweaks/char-select-animation.avif) |

</details>

>[!NOTE]
>The animation is a work in progress, and may (not) be updated later.

### Tabular numbers in scoreboard

>[!WARNING]
>This feature reportedly breaks the scoreboard when used with MelonLoader 0.6.*. If you can't upgrade to later versions, disable the feature via preferences.

This feature makes the scoreboard use a font with numbers of the same width, so the values can be compared more easily:
| Before | After<br>(default) | After<br>(no thousands separator) |
| :---: | :---: | :---: |
| ![not the best image to showcase the accuracy, but take a look at the scores](./readme-images/ui-tweaks/scoreboard-dekoboko.webp) | ![inspired by my downloads dashboard formatting update i did on the same day](./readme-images/ui-tweaks/scoreboard-even-w-separator.webp) | ![a bit of an acquired taste, i guess](./readme-images/ui-tweaks/scoreboard-even.webp) |

The custom font is pretty much the same font, except the symbol for "1" (one); just adjusted for monospace numbers.

By default, thousands are also separated with a space. Set `TabularScoreSeparateThousands` to `false` to disable this.

I tried. Font editing is fun.

### Text fixes for Groove Coaster
This tweak fixes some text formatting issues with the Groove Coaster collab album.

#### Album title
Fullwidth exclamation mark symbol (not supported by some of the fonts) is replaced with a regular one. Space between `'` and `s` in `Let's` is removed:
| Language | Before | After |
| --: | :--: | :--: |
| English<br>(note the `!`) | ![](readme-images/ui-tweaks/gc-title-en-before.webp) | ![](readme-images/ui-tweaks/gc-title-en-after.webp) |
| Korean | ![](readme-images/ui-tweaks/gc-title-ko-before.webp) | ![](readme-images/ui-tweaks/gc-title-ko-after.webp) |
| Japanese<br>Both Chinese<br>(all using the same font) | ![](readme-images/ui-tweaks/gc-title-rest-before.webp) | ![](readme-images/ui-tweaks/gc-title-rest-after.webp) |

#### Groove Prayer level designers
Whitespaces inside `'s` in "`Let's`" for Hard and before `!` for all difficulties are removed:
| State ╲ Difficulty | Easy | Hard | Master |
| --: | :-- | :-- | :-- |
| Before | `Welcome to GROOVE COASTER !` | `Let' s GROOVE !` | `Anytime, anywhere, GROOVE !` |
| After | `Welcome to GROOVE COASTER!` | `Let's GROOVE!` | `Anytime, anywhere, GROOVE!` |

>[!NOTE]
>Both changes are toggled by the same variable. It's currently impossible to use either one without the other. 

### Configuration
This mod's preferences are used to toggle the individual tweaks. In addition, some of them have additional toggles.

The preferences are stored in MelonLoader's default preferences file, `UserData/MelonPreferences.cfg` (relative to game's root directory). Launching the game with the mod installed should create the following section in the file:
```toml
[Bnfour_UITweaks]
# Enables wider album titles on song selection screen.
WiderAlbumTitles = true
# Syncs the spinning cup images for song achievements.
AchievementIconsSync = true
# Syncs the bubble animation for HP and Fever bars.
SyncHpFeverAnim = true
# Syncs HP bar to Fever bar.
SyncHpFeverAnimAlt = false
# Changes text to "AUTO" on the fever bar if automatic fever is enabled.
AutoFeverText = true
# Fixes some texts in options being not uppercase like the rest.
OptionsFullCaps = true
# Restores pre-5.6.0 Song info's achievements header styling.
AchievementsHeaderStyling = true
# Adds an appearance animation for the character selector when song details screen is opened.
CharacterSelectAnimation = true
# Makes score and accuracy numbers in the scoreboard monospace for easy comparing.
TabularNumbersScoreboard = true
# Adds a space separator for thousands in scoreboard, if tabular numbers are on. E.g. 123456 -> 123 456.
TabularScoreSeparateThousands = true
# Fixes minor formatting issues for Groove Coaster collab album.
FixGCTexts = true
```
By default, all toggleable features are enabled. Set a relevant value to `false` to disable a feature.

>[!TIP]
>The mod will notify you when all its features are disabled, and it does nothing.

## Experimental mod (not included in the download)
This is not a mod intended for using. Rather, it's a developmental test bed for me to test random stuff without disruption to existing proper mods. For instance, Album scroll and UI tweaks mods were first implemented (in a very scuffed way; no, I won't show the code ⇀‸↼‶) here and then moved to their own permanent projects.

The project (as published) contains the bare minimum for a mod that is successfully loaded; it does nothing except posting a single message in the log.

# Installation
These are [MelonLoader](https://melonwiki.xyz/) mods. In order to run these, you need to have it installed. Currently, MelonLoader 0.7.5 is supported. While older version may work _(or not ¯\\\_(ツ)\_/¯)_, I won't fix an issue if it's not reproducible on the supported version.

Once you have MelonLoader installed, drop the DLLs of desired mods into the `Mods` folder. Remove to uninstall. Some mods store configuration in MelonLoader's default configuration file, `UserData/MelonPreferences.cfg`. It's preserved regardless of mod install status. Remove the relevant section from the file to reset mod's configuration to default — it will be restored on the first run with the mod installed.

>[!IMPORTANT]
>Scoreboard characters mod requires SkiaSharp libraries (`libSkiaSharp.dll`, `SkiaSharp.dll`) to be placed in `UserLibs` folder.
>  
>Song info would like K4os.Compression.LZ4 library (`K4os.Compression.LZ4.dll`) to be placed in `UserLibs` folder.
>  
>These libraries are included in the download.

Rather than downloading the mods, I suggest (reviewing the source and) building them yourself — this way you'll be sure the mods behave as described. See ["Building from source"](#building-from-source).

Otherwise, please verify the downloads.

## Verification
Every published release is accompanied with SHA256 hashes of every DLL. MelonLoader does print these in console when loading mods, but I suggest to verify the hashes before installation.

For `v39` and later, as long as the Actions logs are retained (90 days after a build), you can check build logs to verify the release process.

# Frequently Asked Questions
_(or, more accurately, "I thought you may want to know this")_

### Is this cheating?
_tl;dr: no_

All mods provide no gameplay advantage whatsoever. You still have to git gud to earn high scores.

- The scoreboard-related mods show information the game already receives directly from its backend API, it's just not shown there by default.  
You can already get this info, for instance, from [musedash.moe](https://musedash.moe/) scoreboards. In fact, this repo was born from my frustration of having to mirror my track selection in-game to the website on another display.
- Album scroll only affects the song selection menu.
- Song info is simply displaying existing data from the game.
- All UI tweaks are purely cosmetic, and so are Color score status, and Softer background dim.
- Fever switch does not add any new stuff to the game, just changes what one toggle switch does.

Unless you count _any_ changes to the game for _any_ purpose as cheating, this is not cheating.

### Will I get banned for using these?
_tl;dr: probably not, but NO WARRANTIES; USE AT YOUR OWN RISK_

As I stated in previous question, I don't believe this is cheating. I've been using these continuously for years, and my account is still there. But there's a reason for the all-caps section of the license about having no warranties: the devs might think otherwise or break the compatibility (un)intentionally.

Remember that you're using the mods **at your own risk**. I have warned you many times in this readme.

### I have other mods. What about compatibility with them?
_tl;dr: ¯\\\_(ツ)\_/¯_

>[!NOTE]
>My mods are currently not compatible with Custom Albums due to conflicting MelonLoader version dependencies. Setups with mods from both repos installed are reported to be broken.

In case there is a breaking incompatibility with other mods, and it can be traced back to mods from this repo (e.g. errors in the log include mod's name), feel free to open an issue, or, better yet, submit a pull request. We'll see what can be done.

### My game is broken because of you and your mods, how can I fix this and blame you?
_tl;dr: uninstall, and remember: NO WARRANTIES_

If you just want to play the game, removing the mods (and maybe the modloader itself) is always an option.
- Please make sure you're using supported (**0.7.5**) version of MelonLoader.  
[UI tweaks' tabular numbers](#tabular-numbers-in-scoreboard) are reported to have issues with older (prior to 0.7.0) MelonLoader versions.
- Try to remove mods not from this repo.
- Try to remove mods and/or modloader and check whether the vanilla game is broken too.

If none of these helps, feel free to open an issue, unless the problem was already reported.

# Building from source
This repo is a run-of-the-mill .NET solution targeting .NET 6. (The tests use latest available SDK — I tend to find and use fancy new stuff with new releases and not to hoard obsolete runtimes.)

The only roadbump is that some libraries required to build it are not included because of file size (and licensing, mostly) issues. Your installation of MelonLoader will generate them for you.

Copy everything from `MelonLoader/Il2CppAssemblies` and `MelonLoader/net6` folders from the game install to the `references` folder of this repo. All DLLs should be placed directly inside into folder, no subfolders needed.

This covers the local references for all projects. (Actually, **most** of the DLLs are not necessary to build the solution; I just don't plan on keeping an accurate and up to date list of required libraries — check the csprojs and the directory-wide props to see which are referenced: `ripgrep` for the `references` folder mentions or something ¯\\\_(ツ)\_/¯)

After installing the dependencies, `dotnet build`.

## Creating a release
<details><summary>Previously on md-mods</summary>
The first 29 releases were formed by hand on my local machine. ¯\_(ツ)_/¯

For `v30`–`v38`, a script that creates an archive in the format the releases are published, also providing the checksums for the DLLs, was used locally. It has been since removed from the repo. You can still check the [last used version at `v38`](https://github.com/bnfour/md-mods/blob/v38/pack_release.sh).
</details>

From `v39` onward, GitHub Actions are used to build and publish the release. Check the [dedicated doc](build/readme.md) for the Actions setup.

## Unit tests
**Very** limited coverage.

Most of the code in this repo is very tightly coupled with the game code and can't be run outside modded Muse Dash. However, there are a few utility classes that are standalone enough to be tested. Better than nothing.

Tests are based on [xUnit 3](https://xunit.net/index.html?tabs=cs). `dotnet test` should work.

## Extra DLLs
>[!TIP]
>The release workflow does the stuff described in the following section automatically and in a more efficient manner.

Some of the mods require third party libraries to be installed in order to work properly. Being free software, these are included in this repo's downloads.

This section covers mods using those NuGet libraries, not already provided by MelonLoader installation.

### Scoreboard characters
Scoreboard characters uses [SkiaSharp](https://mono.github.io/SkiaSharp/index.html) library ([GitHub](https://github.com/mono/SkiaSharp/), [main package NuGet](https://www.nuget.org/packages/SkiaSharp), [native libs NuGet](https://www.nuget.org/packages/SkiaSharp.NativeAssets.Win32)) for image editing. Its DLLs (`SkiaSharp.dll`, `libSkiaSharp.dll`) should be placed in `UserLibs` folder of the modded game install. SkiaSharp is MIT-licensed, and these DLLs are included in downloads for convenience, making the bulk of the download >_<.

>[!WARNING]
>Scoreboard characters will not work at all if SkiaSharp binaries are not provided. Please do not forget to do that.

If you want to get these straight from NuGet instead, you can use `dotnet publish` command:
```bash
dotnet publish -c Release -r win-x64 --no-self-contained ScoreboardCharacters/ScoreboardCharacters.csproj
```
The SkiaSharp DLLs will be placed in `ScoreboardCharacters/bin/Release/net6.0/win-x64/publish` folder.

### Song info
Song info uses K4os.Compression.LZ4 ([GitHub](https://github.com/MiloszKrajewski/K4os.Compression.LZ4), [NuGet](https://www.nuget.org/packages/K4os.Compression.LZ4)) to parse asset bundles faster than game's resource manager can. `K4os.Compression.LZ4.dll` should be placed in `UserLibs` folder of the modded game install. The library is MIT-licensed, and is included in the downloads.

>[!TIP]
>While Song info can work without the library provided (as long as MelonLoader allows missing dependencies), installation is _highly_ recommended for best experience.

To get it from NuGet instead, `publish` Song info's project:
```bash
dotnet publish -c Release -r win-x64 --no-self-contained SongInfo/SongInfo.csproj
```
A copy of `K4os.Compression.LZ4.dll` will be placed in `SongInfo/bin/Release/net6.0/win-x64/publish` folder.

### Notes
Why `win-x64` runtime? There is no native Muse Dash version for GNU/Linux, and I run the game via Proton, so the Windows binaries should work on both Windows and GNU/Linux for the time being. [Mac? No idea.](https://tenor.com/view/13786657)

You can also extract the DLLs from nupkg files manually. Remember match the version with mod's csproj and look for `net6.0` and `win-x64` monikers.
