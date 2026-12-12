<p align="center"><img src="docs/banner.jpg" alt="Clan — a Chinese clan & lineage mod for WorldBox" width="100%"></p>

# Clan — a Chinese clan & lineage mod for WorldBox

Adds a Chinese-style **clan / family** layer to *WorldBox* (0.51.2 + NeoModLoader): same-surname people are gathered into clans automatically, descendants are named by generation characters over 18 generations, the clan elder's surname and the clan's surname are locked to the same character, and a fully Chinese UI gives you the clan wall, lineage tree, ranking and export.

- GUID: `qoder.clan`
- Version: **1.0.3** (2026-12-12)
- Target: WorldBox 0.51.2 ｜ NeoModLoader ｜ `ModType: NEOMOD`

---

## What 1.0.3 changes

1.0.3 does two things: **it removes every trace of the old "Xiuxian / cultivation" integration**, and **it turns the clan panel into a real lineage tool**. Earlier 1.0.x builds reflected into an external cultivation mod to read qi, realms, cultivators and ascensions, and grew a whole "immortal gate" page inside the clan UI. That mod is gone, so those readings were dead weight refreshed every frame. After 1.0.3 this mod is **standalone**: it does not reference, reflect into, or detect any other mod.

**Added**

| Where | What |
| --- | --- |
| Clan wall | Three sort orders (members / generations / newest) plus a 「大宗」-only filter, with the active rule shown on the right |
| Clan card | A crest stamp on the left (first character of the clan name: gold for 大宗, blue otherwise) and a 「字辈 n/18」 sub-line |
| Ranking page | Three boards — clan / 大宗 / generation-character — switchable in one click |
| Lineage page | Copy the lineage to the clipboard, export CSV (opens straight in Excel), export Markdown (master table + per-clan trees) |
| Export | CSV carries all 19 generation slots plus representatives; Markdown puts the full-clan table first, then each clan's tree |

**Removed**

| Where | What |
| --- | --- |
| `联动.cs` | Whole file deleted (cultivator rows, clan fortune, immortal-gate thresholds, realm text, ascension counters, all reflection into `修仙模组.*`) |
| Title bar | The 「仙」 button |
| Immortal-gate page (old layer 5) | Entire page incl. fortune-sorted lists |
| Ranking page | 「仙道榜」 and 「修士榜」, leaving only the member-count clan list |
| Clan card | Secondary line 「修 n 人 ｜ 族运 n」; badge now only shows 「大宗」 (≥60 members) |
| Lineage page | Realm / fortune / realm-distribution text and the `·realm` suffix on representative names |
| Settings page | The 「族运」 card and its recalc button; page height back to 732 |
| Naming | Stripping of `·仙门` / `·仙族` suffixes |
| Layers | The founding page moved from layer 6 to layer 5, with back/redraw/input checks updated |

**Also fixed**

- Version string synced everywhere (`mod.json`, `ModEntry`, startup log, self-check line).
- Five self-drawn icons (tab, found, next generation, next clan, restore) redrawn as transparent stamps under `图标\*.png`.
- Build gate rebuilt: references NML's `Assembly-CSharp-Publicized.dll` (required for `species_id`, `SystemManager.dict`, `NanoObject.name`), and passes csc arguments through a response file so Chinese/space paths are not split.

**Kept**

- The 1.0.2-fix1 surname correction (elder surname / household surname / clan surname forced to one character), `命名.校齐`, `改名.齐人物`.
- The panel still **never** opens by itself — only F8 or the side tab.

---

## Features

1. **Automatic clan founding** — same-surname groups that reach a size threshold become a clan; elder and clan surname are locked together.
2. **Generation naming** — each clan gets a generation character sequence (18 by default, optional cycling); names are `surname + generation char + given name`, women included by default.
3. **Surname correction** — every 3 rounds (≤200 people per round) walks Chinese-named people with a clan or household and repairs mismatches.
4. **Clan wall** — member count, elder, highest generation and 「大宗」 status at a glance.
5. **Lineage page** — 18 generation slots, used generation characters, representative people, per-clan export.
6. **Ranking** — sorted by member count, click a row to jump to its lineage.
7. **Lineage mini-window** — F8 to toggle, draggable, remembers its position.
8. **Fully Chinese UI** — plus a 6400+ entry localization key table exported on load to `工具\out\键表.txt`.

---

## Screenshots

Real 1.0.3 captures (empty game, shown only to make the panel structure clear).

<p align="center">
<img src="https://raw.githubusercontent.com/H-9W/ShiClan/main/%E6%88%AA%E5%9B%BE/1-%E6%9D%BF%E5%9D%97%E9%A1%B5.png" width="370" alt="Overview page">
<img src="https://raw.githubusercontent.com/H-9W/ShiClan/main/%E6%88%AA%E5%9B%BE/2-%E6%97%8F%E5%8D%A1%E5%A2%99%E6%8E%92%E5%BA%8F%E6%9D%A1.png" width="370" alt="Clan wall">
</p>

<p align="center">
<img src="https://raw.githubusercontent.com/H-9W/ShiClan/main/%E6%88%AA%E5%9B%BE/3-%E6%8E%92%E8%A1%8C%E4%B8%89%E6%A6%9C.png" width="560" alt="Ranking page">
</p>

---

## Install

1. Close the game.
2. Drop the `氏族` folder into:

   ```
   <game>\worldbox_Data\StreamingAssets\mods\
   ```

   You should then have `mods\氏族\mod.json` at that level — no extra nesting.
3. Delete the old compile cache (mandatory when switching builds):

   ```
   <game>\worldbox_Data\StreamingAssets\mods\NML\CompiledMods\QODER_CLAN.dll
   <game>\worldbox_Data\StreamingAssets\mods\NML\CompiledMods\QODER_CLAN.pdb
   ```

4. Start the game. NML compiles `源码\*.cs` automatically. In `Player.log` you should see:

   ```
   [氏族] 阶段 Init：氏族模组 v1.0.3 进了游戏
   [氏族] 阶段 OnModLoad：配置 读到 11/11 项 ｜ ...
   [氏族] 阶段 PostInit：图标 自研图标：5/5 张，全部回读命中 ｜ ...
   [氏族] 页签：氏族页签已建：shiclan_tab
   ```

---

## Usage

- Open the panel from the right-hand tab bar (the 「族」 stamp icon) or press **F8** for the lineage window.
- Five layers: **overview → clan wall → lineage → settings → ranking**, plus a custom founding page (no clan is ever created without confirming that page).
- The panel is draggable, remembers its position, is transparent/borderless, stays on top, and never auto-opens.

---

## Configuration

Group `shiclan_main`, 11 items:

| Key | Type | Default | Meaning |
| --- | --- | --- | --- |
| `shiclan_enabled` | bool | on | Master switch |
| `shiclan_take_names` | bool | on | Take over nameplates (renaming) |
| `shiclan_gen_gap` | int | 18 | Years per generation (8–30) |
| `shiclan_zi_cycle` | bool | on | Cycle generation characters when exhausted |
| `shiclan_female_gen` | bool | on | Women also get a generation character |
| `shiclan_long_clan` | bool | on | Use long clan names |
| `shiclan_style_other` | bool | on | Chinese style for non-human species |
| `shiclan_live_watch` | bool | on | Live naming for newcomers |
| `shiclan_hotkey` | bool | on | Enable F8 |
| `shiclan_open_on_load` | bool | off | Auto-expand panel on load (off by default) |
| `shiclan_name_style` | int | 0 | Clan name style (0–2) |

---

## Build from source

```powershell
& .\工具\编译校验.ps1   # C# 5 gate, output 工具\out\氏族.dll
& .\工具\画图标.ps1     # redraw the 5 icons (only if missing)
& .\工具\装机.ps1       # install into the game and clear the cache
```

Requires `csc.exe` from .NET Framework 3.5/4.0 (`Framework64\v4.0.30319`), the game's `Managed` assemblies, `mods\NML\Assembly-CSharp-Publicized.dll` (mandatory — the plain one fails on protected members), and `mods\NeoModLoader.dll`.

---

## Version history

- **v1.0.3** (2026-12-12): cultivation integration fully removed (`联动.cs`, immortal-gate page, cultivation rankings, fortune card, cultivator/realm annotations); layers 6 → 5; version bumped end to end; icons redrawn; build gate moved to the Publicized assembly + response file.
- **v1.0.2-fix1** (2026-12-09): fixed "elder is Li but the clan is Bai" surname mismatch — three surname channels now all read the actual elder/household surname, `命名.校齐` corrects every 3 rounds, a founded clan's surname is locked.
- **v1.0.2** (2026-12-09): settings page redesign, draggable and non-auto-opening panel, per-clan/all-clan export.
- **v1.0.1-fix1** (2026-12-09): fixed tab icon loading and the missing first redraw.
- **v1.0.1** (2026-12-08): lineage window, ranking, 18 generation slots.
- **v1.0.0** (2026-12-08): skeleton — founding, generation naming, clan wall.

## Downloads

| File | Size | SHA-256 | Note |
| --- | --- | --- | --- |
| `ShiClan-1.0.3.zip` | see `SHA256SUMS.txt` | see `SHA256SUMS.txt` | Current build, source + icons + tools + compiled dll |
| `ShiClan-1.0.2-fix1.zip` | 125,647 B | `97F8C73DC11B5D4215F7D2C661907272455474814CECEB53A7008A6F2651A7EA` | History (file lost with the old project folder; checksum record only) |
| `ShiClan-1.0.2.zip` | 109,785 B | `53628EAFDA55E48D45995B5FCFC51C0E5FD5DA97D4570293768CB7F90925808D` | History (same) |
| `ShiClan-1.0.1-fix1.zip` | 106,646 B | `D9FE7607784DD997F358125CE79F65F9061FDB3D5E2F56D2CFED80660E5F1B21` | History (same) |

### 1.0.3 checksum

A zip cannot contain its own hash, so the checksum lives in `SHA256SUMS.txt` next to the archive (`hash  filename`, verifiable with `certutil -hashfile ShiClan-1.0.3.zip SHA256`).

---

## Known limitations

- The 1.0.3 source was reconstructed by decompiling the previous build (the original project folder had been emptied). **Chinese code comments cannot be restored**; logic and all UI strings are intact.
- Loading an old save may briefly show inconsistent surnames on already-renamed characters; `命名.校齐` converges within 3 rounds.
- Verified by offline compile and load logs only; no long multi-generation soak test.

## License

MIT — see `LICENSE`.
