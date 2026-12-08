<p align="center"><img src="docs/banner.jpg" alt="ShiClan · WorldBox Mod" width="100%"></p>

<p align="center">
  <a href="../../releases/latest"><img src="https://img.shields.io/badge/version-1.0.1-c8a55b?style=for-the-badge&labelColor=1b1f1c"></a>
  <img src="https://img.shields.io/badge/platform-WorldBox%20%C2%B7%20NeoModLoader-2f6f52?style=for-the-badge&labelColor=1b1f1c">
  <img src="https://img.shields.io/badge/C%23-5-3a6ea5?style=for-the-badge&labelColor=1b1f1c">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-b5651d?style=for-the-badge&labelColor=1b1f1c"></a>
</p>

<p align="center">
WorldBox names its clans by gluing English syllables together. <b>ShiClan</b> replaces them with the old Chinese gentry pattern:<br>
<b>commandery + surname + clan name</b> (e.g. 陇西李氏), plus <b>18-character generation poems</b> that hand out one name per generation,<br>
and a <b>19-cell ancestor chart</b> (nine up, self, nine down) showing how many people sit in each generation and where the patriarch stands.
</p>

<p align="center">
  <a href="README.md">中文</a> ·
  <a href="#install">Install</a> ·
  <a href="#ui">UI</a> ·
  <a href="#what-it-does">Features</a> ·
  <a href="#naming">Naming</a> ·
  <a href="#config">Config</a> ·
  <a href="#cultivation-mod-integration">Cultivation</a> ·
  <a href="#download">Download</a> ·
  <a href="#changelog">Changelog</a>
</p>

> Names only. Population caps, inheritance and diplomacy rules are untouched.

---

## Install

1. Download the latest `ShiClan-<version>.zip` from the [latest release](../../releases/latest) and unzip it.
2. Drop the whole `氏族` folder into:

   ```
   ...\worldbox_Data\StreamingAssets\mods\
   ```

3. Make sure [NeoModLoader](https://github.com/Kello-jo/NeoModLoader) is installed — `mod.json` declares `NEOMOD`.
4. Launch the game. This log line means it loaded:

   ```
   [氏族] 阶段 Init：氏族模组 v1.0.1 进了游戏
   ```

> NML compiles `源码\*.cs` at runtime; you do not need to build anything. Edit a `.cs` file, relaunch, done.

---

## UI

The panel never opens on its own — loading a world, restarting, switching saves are all silent.

| Layer | What you see | How to get there |
|---|---|---|
| **0 · Kindred** | Four cards: Human / Orc / Elf / Dwarf, each showing 「N clans ｜ M people」, plus an "Other" card when non-standard clans exist. Footer shows clan count, enrolled people, eligible people, great-clan count | Tap a card |
| **1 · Clan wall** | Clan cards, 10 per page: name, population, patriarch, highest generation, index, 「大宗」 at ≥60 people, 「修 n 人」 when the cultivation mod is installed | Tap a clan |
| **2 · Genealogy** | Clan name + four stat blocks, an 18-character poem row (past = gold, current = blue, future = grey), and the 19-cell ancestor chart (title ｜ count ｜ notable member · realm) | Six buttons: extend generations / found another clan / restore original names / export this clan / export all |
| **3 · Settings** | Seven toggles + generation-gap stepper, applied immediately | 「设」 in the title bar |
| **4 · Ranking** | Top 7 clans by population (tap a row to jump into its genealogy), great-clan stats, plus a cultivator board when the cultivation mod is installed | 「榜」 in the title bar |
| **Immortal gate** | Qi density, cultivator count, ascensions, immortal-gate clans; clans with cultivators ranked by clan fortune; recent events | 「仙」 in the title bar |

```mermaid
flowchart LR
    L0["Layer 0 · Kindred<br/>Human / Orc / Elf / Dwarf"]
    L1["Layer 1 · Clan wall<br/>10 clans / page"]
    L2["Layer 2 · Genealogy<br/>19 cells + poem"]
    SET["Settings<br/>7 toggles + gap"]
    RANK["Ranking<br/>clans / great clans / cultivators"]
    IMM["Immortal gate<br/>fortune rank · events"]
    L0 --> L1 --> L2
    L0 -. "set" .-> SET
    L0 -. "rank" .-> RANK
    L0 -. "immortal" .-> IMM
```

Hold the title bar to drag the whole panel; 「刷」 re-reads live data, 「×」 collapses, 「‹」 goes back, Esc behaves like back. The panel repaints only on open, page turn and action — never on a timer — to avoid a rebuild every second.

Two entry points: the <kbd>F8</kbd> hotkey (can be disabled in settings) and the 「氏族」 tab in the bottom bar.

---

## What it does

- **Found a clan** — group adults that are civilised and clanless into a clan, give it a Chinese name, draw one 18-character generation poem.
- **Extend generations** — assign the generation character for each rank and rename members who still lack a Chinese name.
- **Restore original names** — revert only the names this mod changed; everything else is left alone.
- **Export** — dump the 19 cells and the poem into `族谱\` as txt; existing files get a timestamp suffix instead of being overwritten.
- **Live renaming** — new births, new clans, and new kingdoms / cities / families / civilisations / languages / religions / alliances / subspecies are renamed within ~0.3 s (one scan every 20 frames).

## Naming

- **Humans**: `commandery + surname + clan` — 陇西李氏, 琅琊王氏; short mode keeps surname + clan only.
- **Elves**: surname + clan · nature word (风氏·银月林). **Orcs**: tribe + 部 (黑石部). **Dwarves**: forge + 氏 (铁炉氏). **Others**: nocturnal word + 氏 (幽冥氏).
- **People**: surname + generation character + one-character given name (李承宗). Whether women receive generation characters is configurable.
- **Poems**: 16 poems of exactly 18 characters, chosen by clan id, shared by the whole clan; from generation 19 the cycle setting decides whether it starts over.

## The 19 cells

> Up: father, grandfather, great-grandfather, 4th–9th ancestors (高祖 … 鼻祖)
> Self
> Down: son, grandson, great-grandson, 玄孙, 来孙, 晜孙, 仍孙, 云孙, 耳孙

A real father chain is always followed upwards. Without one, generations are estimated from the founding ancestor's age and `shiclan_gen_gap` (18 years by default). Recursion is depth-capped, so it cannot hang.

---

## Config

`default_config.json`, group `shiclan_main`:

| Key | Type | Default | Effect |
|---|---|---|---|
| `shiclan_enabled` | Bool | `true` | Master switch |
| `shiclan_take_names` | Bool | `true` | Take over every name on the map |
| `shiclan_gen_gap` | Int | `18` | Years per generation when no father chain exists (8–30) |
| `shiclan_zi_cycle` | Bool | `true` | Restart the poem after 18 generations |
| `shiclan_female_gen` | Bool | `true` | Women also receive generation characters |
| `shiclan_long_clan` | Bool | `true` | Legacy switch, superseded by `shiclan_name_style` in 1.0.1 (kept so old configs still load) |
| `shiclan_name_style` | Int | `0` | Clan-name pattern: `0` surname + 氏 / `1` settlement + surname + surname-clan / `2` commandery + surname + clan |
| `shiclan_style_other` | Bool | `true` | Chinese-style patterns for elves / orcs / dwarves |
| `shiclan_live_watch` | Bool | `true` | Live renaming |
| `shiclan_hotkey` | Bool | `true` | F8 opens the panel |
| `shiclan_open_on_load` | Bool | `false` | Auto-expand on load. Off by default |

Toggles in the settings page only affect the current session in memory; edit the JSON for permanent changes.

---

## Cultivation mod integration

Bidirectional and reflection-based — nothing breaks when the other mod is absent.

```mermaid
flowchart LR
    subgraph ShiClan
        A1["Cultivators join clans<br/>via Actor.clan"]
        A2["Clan fortune<br/>cultivators×2 + ascensions×10 + great clans×5"]
        A3["Immortal gate<br/>fortune ≥ 25"]
    end
    subgraph Cultivation
        B1["Qi gathering bonus<br/>1.05 + fortune×1% + +2% per Nascent Soul"]
        B2["Spirit root inheritance<br/>35% same tier"]
        B3["Event log carries clan name<br/>entry / breakthrough / ascension"]
    end
    A1 --> B1
    A2 --> B3
    A3 --> B3
    B2 --> A1
```

- **ShiClan → cultivation**: qi gathering scales with clan fortune (capped ×1.5); a high-tier spirit root in the clan gives descendants a 35% chance of the same tier; entry, breakthrough and ascension are logged as 「陇西李氏·李承宗 破入 金丹」; the cultivation mod's own dashboard gains a clans page.
- **Cultivation → ShiClan**: cultivators are grouped into clans, clan fortune uses the same formula, qualifying clans get a 「·仙门」 suffix, notable names in the 19 cells carry their realm, and a new 「仙」 page lists Qi density, cultivators, ascensions and immortal-gate clans.

---

## Repository layout

```
氏族/
├─ mod.json                  # GUID qoder.clan, ModType NEOMOD, version 1.0.1
├─ default_config.json       # 11 settings, group shiclan_main
├─ 源码/                     # all C# sources, compiled by NML at runtime
├─ 图标/                     # 256×256 icons for the tab and action buttons
├─ 族谱/                     # where "export genealogy" writes
├─ 工具/                     # offline checks (C# 5 syntax gate, icon generator, input sims)
├─ docs/banner.jpg           # repository banner
├─ .github/                  # issue forms and release workflow
├─ CHANGELOG.md / LICENSE / README_EN.md
```

## Local checks

```powershell
# C# 5 syntax gate — stricter than NML's Roslyn, so passing here means NML will pass too
powershell -ExecutionPolicy Bypass -File .\工具\编译校验.ps1

# config sanity
Get-Content .\mod.json -Raw | ConvertFrom-Json | Out-Null
Get-Content .\default_config.json -Raw | ConvertFrom-Json | Out-Null
```

> The syntax gate needs a local WorldBox install (the script's `$游戏` variable points at `worldbox_Data`). CI only validates JSON and structure, it does not compile.

---

## 1.0.1 refinements

**Snapshot-based readings (`检测.cs`)** — the panel used to re-scan every actor on every repaint (kindred layer once, footer again, ranking page again). Now one snapshot is reused for 2.5 s; repaints only read fields, and 「刷」 or the settings-page 「立即重扫」 forces a recount. Clan count, enrolled people, great clans and largest clan come from a single pass over `读数.族表`, with `检测.大宗线 = 60` as the only threshold, and 「可立族」 still matches `动作.立族()` line by line. New readings: cultivators, immortal-gate clans, unreadable containers — plus a 「检测快照」 card in settings showing the snapshot age and a rescan button.

**Panel polish** — every button has its own hover tint (blue buttons brighten instead of going flat grey); double-click the title bar to re-centre; dragging is clamped so the panel can never leave the screen; the subtitle is width-limited so it no longer slides under the 「仙」 button; the four genealogy stat blocks sit on a 166 px grid and no longer overflow by 4 px; the footer note shifts down 100 px when an 「其他族」 card is present; the genealogy index row and the generation-poem heading split duties; 「name · realm」 truncates past 9 characters; pagination stops at the last page; the cultivator board shows each member's clan.

**Allocation** — hit-testing reuses a corner array instead of allocating a thousand small arrays per second.

---

## 1.0.1-fix1 — surname-first naming and the found-a-clan entry

- **Surname follows the person**: the founding page defaults the surname to the patriarch's first character (唐三 → 唐氏) instead of a random draw from a 70-surname pool; press 「换姓」 to override with a picked surname / commandery.
- A surname missing from the commandery table leaves the commandery blank, so no more 「陇西唐氏」 style mismatches.
- **Settlement** is the city's current Chinese name (city / town / village suffix preserved); falls back to the place-name pool, then to 「未取到」 with the pattern greyed out.
- **Layer 6 founding page**: pick a patriarch (sorted by age, rerollable), change the surname, preview the three name patterns live, edit the clan name, cycle 16 poems, switch between 18 and 19 cells. 「立族」 now only opens the page; 「确认立族」 builds the clan and jumps straight to its genealogy.
- After founding, the patriarch keeps his original name; only members whose name clashes with the new surname are renamed.
- **NML cache**: NML prefers `mods\NML\CompiledMods\QODER_CLAN.dll`. Delete that file after swapping sources, or the old code keeps running.

---

## Download

| Version | File | Size | Platform | Date |
|---|---|---|---|---|
| 1.0.0 | [ShiClan-1.0.0.zip](../../releases/download/v1.0.0/ShiClan-1.0.0.zip) | ≈ 89 KB | WorldBox + NML | 2026-12-08 |
| 1.0.1 | [ShiClan-1.0.1.zip](../../releases/download/v1.0.1/ShiClan-1.0.1.zip) | ≈ 92 KB | WorldBox + NML | 2026-12-09 |
| 1.0.1 (fix1) | [ShiClan-1.0.1-fix1.zip](../../releases/download/v1.0.1-fix1/ShiClan-1.0.1-fix1.zip) | ≈ 103 KB | WorldBox + NML | 2026-12-09 |

> Unzip and drop the whole `氏族` folder into `worldbox_Data\StreamingAssets\mods\`. Checksums and notes live in [CHANGELOG.md](CHANGELOG.md) and the matching release.

## Changelog

See [CHANGELOG.md](CHANGELOG.md). Version rows are appended, never merged.

## License

[MIT](LICENSE) © 2026 QODER. Not affiliated with WorldBox or its developers. Provided as-is.
