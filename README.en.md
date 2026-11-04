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

The full changelog (1 entry) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# LootRadius (SPT 4.1 port)

Opening your inventory gathers **nearby loose items into a panel on the right**, so you no longer need to look at the ground to pick up each item.

> **Original author · Original repository**
> **DrakiaXYZ** — https://github.com/DrakiaXYZ/SPT-LootRadius
>
> This repository is a **fork** of the original above. Features are unchanged; it is only **ported to build and run on SPT 4.1**.

## Usage

During a raid, open your inventory (`Tab`) to see the **Nearby Items** panel on the right. Loose items within range appear there; take them with Ctrl+click or drag them. Items you do not take return to their original positions when you close the inventory.

Set the radius in the **BepInEx Configuration Manager (F12) → `1. General` → `Loot Radius`** (default 2 m, range 0~10 m).

Quest items cannot be dragged from this panel. Items without line of sight are also excluded, except within 0.35 m underfoot, allowing slightly buried items to be picked up.

## Installation — build it yourself

The SPT launcher reads the referenced **`spt-reflection` assembly version** to determine the target SPT version. A mismatch prevents the game from starting:

> These mods were built for a different version of SPT than the one you are running (4.1.5):
> DrakiaXYZ-LootRadius.dll (built for SPT 1.0.0)

You therefore **cannot simply use a DLL built by someone else**; build against your own SPT installation:

```
dotnet build SPT-LootRadius.csproj -c Release
```

The default `SptRoot` is `E:\SPT 4.1`, so build directly if that matches. Output automatically copies to `BepInEx\plugins\`. There is no server mod.

Building against a placeholder `spt-reflection.dll` (version 1.0.0.0) produces a DLL that **compiles but is rejected by the launcher**, so the build now stops with an error in that case.

## Changes for the 4.1 port

The original targets **SPT 3.11** (`BepInDependency("com.SPT.core", "3.11.0")`). Client deobfuscation between 3.11 and 4.1 left **none of this mod's old type names intact**. All were located again by comparing against the actual 4.1.5 `Assembly-CSharp.dll`.

### Type/member names

| 3.11 (obfuscated) | 4.1 (actual name) |
| --- | --- |
| `StashItemClass` | `EFT.InventoryLogic.Stash` |
| `StashGridClass` | `EFT.InventoryLogic.Grid` |
| `GClass2924` | `EFT.InventoryLogic.GridItemCollection` |
| `StashGridClass.GClass3784` | `Grid.NoFreeSpaceError` |
| `StashGridClass.GClass3785` | `Grid.ItemFiltersWontAllowError` |
| `StashGridClass.GClass3786` | `Grid.ItemNotInGridError` |
| `GClass3207` | `EFT.InventoryLogic.GridAddResult` |
| `GClass3205` | `EFT.InventoryLogic.ContainerRemoveResult` |
| `GStruct455<T>` | `Diz.LanguageExtensions.OperationResult<T>` |
| `GInterface381` | `IContainerResizeResult` |
| `GStruct395` | `NoContainerResizeResult` |
| `GStruct396` | `GridResizeResult` |
| `XYCellSizeStruct` | `IntVec2` |
| `GEventArgs3` | `RemoveItemEventArgs` |
| `GameWorld.GStruct126` | `GameWorld.ItemOwnerWorldData` |
| `TraderControllerClass` | `EFT.InventoryLogic.ItemController` |
| `ItemFactoryClass` | `EFT.ItemFactory` |
| `InteractionsHandlerClass` | `EFT.InventoryLogic.ItemManipulator` |
| `ItemContextAbstractClass` | `EFT.InventoryLogic.ItemContext` |
| `AddViewListClass` | `EFT.UI.UIParent` |
| `LayerMaskClass` | `LayersMaskController` |
| `method_9` | `Grid.PlaceItem` |
| `method_10` | `Grid.RemoveItem` |
| `dictionary_0` / `list_0` | `GridItemCollection.Items` / `.ItemsList` |
| `containedGridsView_0` | `SearchableItemView._containedGridsView` |
| Unnamed `CompoundItem[]` field in `ItemUiContext` | `_rightPanelItem` |
| Unnamed `IItemOwner` field in `GridView` | `_itemOwner` |

### Four structural changes beyond renaming

**1. `ItemsPanel.Close` no longer exists.**
4.1's `ItemsPanel` does not declare `Close` itself. Inherited `UIElement.Close()` handles closing, disposes the panel's `UI` list, and sets `_wasClosed`. The patch therefore targets `UIElement.Close()` with an `is ItemsPanel` filter.

Compiler-generated `ItemsPanel.CG_method_1` marks the exact panel-close point and would allow a narrower patch, but `CG_` names are **index-based names** assigned by deobfuscation and shift between builds. `UIElement.Close` is a real public method and does not have that issue.

**2. `Stash` grid storage changed from an array to a dedicated field.**
In 3.11, `stash.Grids = new StashGridClass[] { myGrid }` was enough. In 4.1, `Stash` also has a `_grid` field of type `Stash.StashGrid`. The game's constructor shows `_grid` and `Grids[0]` referencing **the same object**:

```csharp
_grid = new StashGrid(template.Grids[0], this);
Grids = new Grid[1] { _grid };
```

The custom grid now **inherits `Stash.StashGrid`**, rather than `Grid`, and is assigned to both. Setting only `Grids` leaves `_grid` pointing to the factory's original grid.

**3. `GridView.OnItemRemoved` is now an explicit interface implementation.**
It cannot be called directly as `gridView.OnItemRemoved(...)`; cast to `IRemoveHandler`.

**4. UI methods gained parameters.**
`ItemsPanel.Show` grew from 4 to **14** parameters, and `SimpleStashPanel.Show` from 6 to **8** (adding `sortingTable` and `searchAvailability`). Harmony binds by name, so postfixes only need required arguments, but direct `SimpleStashPanel.Show` calls must supply the new ones. Loose loot is already searched, so `EStashSearchAvailability.All` is passed.

### Other changes

- Old csproj → SDK style; `net471` → `netstandard2.1`.
- Removed `..\..\` relative paths, which only resolved when the repository was **exactly two folder levels inside** SPT; clones elsewhere silently lost all references. Paths now use `SptRoot` and fail with an explanation if incorrect.
- Removed `Properties/AssemblyInfo.cs`, moving values into the csproj.
- Obsolete `SHA256Managed` → `SHA256.Create()`. **Identical hashes preserve stash IDs in existing profiles**.
- `BepInDependency` 3.11.0 → 4.1.0

## Building

```
dotnet build SPT-LootRadius.csproj -c Release
```

Default `SptRoot`: `E:\SPT 4.1`. Override with `-p:SptRoot="D:\내경로"` (your path). Builds automatically copy to `BepInEx\plugins\`; disable with `-p:SkipDeploy=true`, or force deployment outside Windows with `-p:OS=Windows_NT`.

The build log shows the referenced SPT version:

```
spt-reflection 4.1.5.0 - plugin will be stamped for that SPT version.
```

## Verification

- **Compiled against actual 4.1.5 `Assembly-CSharp.dll`: zero warnings.**
- **All 42 harness checks passed.** Reflection directly checked what the compiler cannot:
  - All three fields resolved through `AccessTools.Field` exist with the correct types (wrong names compile but return `null` at runtime).
  - All five Harmony targets resolve through `GetMethod`.
  - **Five `ItemsPanel.Show` parameter names**: Harmony binds by name, so renamed parameters silently stop being supplied.
  - `ItemsPanel` inherits `UIElement` and does not declare `Close`, as required by the patch strategy.
  - All four overridden `Grid` members are actually virtual.
  - `Stash._grid` is of type `Stash.StashGrid`, justifying the custom grid's base class.
  - `GridView.OnItemRemoved` truly cannot be called directly.
- **Not yet tested in-game.**

## License

Original author: DrakiaXYZ. See `LICENSE.txt`.
