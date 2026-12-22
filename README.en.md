<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** DrakiaXYZ
- **Original Repository:** SPT-LootRadius
- **Original Link:** https://github.com/DrakiaXYZ/SPT-LootRadius
- **License:** See upstream repository
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (2 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# LootRadius

Opening your inventory in a raid gathers **nearby loose items into a panel on the right**, so you no longer need to look at the ground to pick up each item.

Current baseline: **SPT 5.0**. Client only (no server mod).

On SPT 4.1, use the [previous release (4.1)](https://github.com/danyhappy564-cmyk/SPT-LootRadius-zzap--Bootleg-/releases/tag/4.1). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/SPT-LootRadius-zzap--Bootleg-/tree/refs/heads/4.1).

> **Original author · Original repository**
> **DrakiaXYZ** — https://github.com/DrakiaXYZ/SPT-LootRadius
>
> This repository is a **fork** of the original above, with the same features.

## Usage

Open your inventory (`Tab`) during a raid to see the **Nearby Items** panel on the right.

- It lists items within range that are in line of sight. Items within 0.35 m of your feet are listed even without line of sight, for things slightly buried in the floor.
- Take items with Ctrl+click or by dragging them.
- Anything of yours that you put into the panel is dropped on the ground when you close the inventory.
- Items you do not take stay where they were.
- Quest items cannot be dragged from this panel.

## Settings (F12)

| Setting | Default | Range |
|---|---|---|
| `1. General` → `Loot Radius` | 2 m | 0–10 m |

## Installation

Extract `DrakiaXYZ-LootRadius-2.0.0.zip` from the release into your SPT folder.

| File | Location |
|---|---|
| `DrakiaXYZ-LootRadius.dll` | `BepInEx/plugins/` |

## Build

```
dotnet build SPT-LootRadius.csproj -c Release
```

This creates `release/DrakiaXYZ-LootRadius-<version>.zip`. No game installation is needed to build.

## License

Original author: DrakiaXYZ. See `LICENSE.txt`.
