# Vivi and the Magic Island

[![Patch v1.0.0](https://img.shields.io/badge/patch-v1.0.0-25855a?style=flat-square)](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases/tag/v1.0.0)
![Windows x64](https://img.shields.io/badge/platform-Windows%20x64-2563a9?style=flat-square)
![English](https://img.shields.io/badge/language-English-25855a?style=flat-square)
[![Installer downloads](https://img.shields.io/github/downloads/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/v1.0.0/Vivi_EN_Online.bat?displayAssetName=false&label=installer%20downloads&style=flat-square&color=2563a9)](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases)

**Unofficial English translation & bug fixes** for the original Windows game by X-Rabbit.

[**Download installer**](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases/download/v1.0.0/Vivi_EN_Online.bat) · [**Download manual patch**](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases/download/v1.0.0-G-F/Vivi_EN_Manual_v1.0.0.7z) · [FAQ](FAQ.md) · [Changelog](CHANGELOG.md)

Play through the story in English, from the opening dialogue to the end credits. The patch also translates menus, character names, tutorials, stage descriptions and Artwork captions.

## Installation

Close the game and choose **one** method. Both apply the same translation and fixes.

| Method | Download | Restoring the original |
| --- | --- | --- |
| [Windows installer](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases/download/v1.0.0/Vivi_EN_Online.bat) | Small BAT file, then 2.23 MB of patch data | Built-in backup and restore |
| [Manual installation](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases/download/v1.0.0-G-F/Vivi_EN_Manual_v1.0.0.7z) | 386 MB archive, about 1.13 GB extracted | Keep your own backup before replacing files |

### Windows installer

Allow about 2 GB of free space. You only need the BAT file.

1. Place `Vivi_EN_Online.bat` next to the game’s `.exe` file.
2. Run `Vivi_EN_Online.bat`.
3. Select **1 — Install English Translation**.

Keep the `Vivi_EN_Backup` folder. The installer leaves your saves in place.

### Manual installation

Before you start, copy the original `data.unity3d` and `Managed/Assembly-CSharp.dll` from the game’s `_Data` folder to a safe location outside the game folder.

1. Extract `Vivi_EN_Manual_v1.0.0.7z` to a temporary folder.
2. Copy the extracted `ヴィヴィと魔法の島_Data` folder into the game folder next to the executable.
3. Merge the folders and choose **Replace the files in the destination**.

## What’s fixed

| Where | What changed |
| --- | --- |
| Opening sequence | Fixed a black screen after the handshake that could block the transition to Stage 2 unless you skipped the scene. |
| Stage 2 | Separated the jump and aim prompts in the climbing tutorial. |
| Stage 9 | Made the rock-throwing instructions smaller and placed **Left Click** and **Right Click** on opposite sides of Alps. |
| Stage 16 | Fixed a door that could ignore **R** after the Mandragora unlocked it. Translated the remaining locked-door message. |
| Stage 16 chase | Restored movement after a checkpoint restart in the room with the lantern and crate. |
| Pause menu | Shortened the checkpoint option to fit the menu panel. |
| Artwork | Wrapped captions to keep them inside the illustrations and clear of the controls. |
| End credits | Resized the text and separated overlapping roles and names. |

## Restore the original game

Close the game first.

- **Installer** — Run the BAT, select **3 — Restore Original Game** and confirm with **Y**.
- **Manual** — Copy your two original files back to their original locations. Leave the rest of the game folder intact.

## Project files

[Releases](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases) · [Installer source](Source/) · [File checks and recovery](SECURITY.md)

## Credits

| Role | Contributor |
| --- | --- |
| Original game | X-Rabbit |
| English translation | ChatGPT (GPT-6) |
| Project lead, playtesting and QA | Leonora’s Debauchery |

If you [report an issue](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/issues/new), please include the stage number, what happened and the steps to reproduce it. A screenshot helps with text and layout problems.
