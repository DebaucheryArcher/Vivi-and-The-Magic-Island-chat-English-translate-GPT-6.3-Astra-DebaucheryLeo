# Vivi and the Magic Island

**Unofficial English translation & bug fixes** · Windows 64-bit · Original game required

[**Download the installer**](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases/download/v1.0.0/Vivi_EN_Online.bat) · [Releases](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases) · [Report an issue](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/issues/new)

Play through the story in English, from the opening dialogue to the end credits. The patch also translates menus, character names, tutorials, stage descriptions and Artwork captions.

## Installation

Close the game before you start. Allow about 2 GB of free space for installation and backups.

1. Place `Vivi_EN_Online.bat` next to the game’s `.exe` file.
2. Run `Vivi_EN_Online.bat`.
3. Select **1 — Install English Translation**.

You only need the BAT file. It downloads the 2.23 MB patch from GitHub, checks the files and backs up the originals. If you already have the matching patch folder, the installer reuses it. Your saves stay in place.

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

Keep the `Vivi_EN_Backup` folder. Close the game, run the same BAT file and select **3 — Restore Original Game**. Confirm with **Y**. Restoration works offline.

<details>
<summary>Compatibility and file details</summary>

- The installer uses 64-bit Windows PowerShell and checks the original files before applying the patch. If it reports incompatible files, start with a clean copy of the game.
- The patch updates `data.unity3d` and `Managed/Assembly-CSharp.dll`. It does not include the game.
- Select **2 — Check for Updates** to check the latest patch version on GitHub.
- [VirusTotal report for this installer](https://www.virustotal.com/gui/file/a1feb81a3d50d4f5e2c03dbd5c6042880127d643250e30f6b4657383bfc3336c)

</details>

## Credits

| Role | Contributor |
| --- | --- |
| Original game | X-Rabbit |
| English translation | ChatGPT (GPT-6) |
| Project lead, playtesting and QA | Leonora’s Debauchery |

If you spot an issue, please include the stage number, what happened and the steps to reproduce it. A screenshot helps with text and layout problems.
