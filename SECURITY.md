# Installer checks and recovery

[Installation](README.md#installation) · [Source code](Source/) · [Release files](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases/tag/v1.0.0)

## What runs on your PC

The BAT uses Windows PowerShell to compile the C# source included in the same file. It reads the game files locally. The download step retrieves a manifest and two data patches over HTTPS from GitHub. Option **2** asks the GitHub API for the latest release tag.

The installer checks file sizes and SHA-256 values before it applies the patch. It stages both outputs, checks their hashes, then replaces the game files. The installer does not request your GitHub credentials or upload your saves.

## Files affected

| Location | Purpose |
| --- | --- |
| `*_Data/data.unity3d` | Game resources and text |
| `*_Data/Managed/Assembly-CSharp.dll` | Game assembly updated by the patch |
| `Vivi_EN_Backup/` | Original copies required for restoration |
| `Vivi_EN_Package_v1.0.0/` | Cached download for this patch |

## SHA-256 for v1.0.0

To check the installer, open PowerShell in its folder and run `Get-FileHash .\Vivi_EN_Online.bat -Algorithm SHA256`. Compare the result with the first line below. If it differs, stop and check which release you downloaded.

```text
a1feb81a3d50d4f5e2c03dbd5c6042880127d643250e30f6b4657383bfc3336c  Vivi_EN_Online.bat
5870937571bed86723d9a4e53754eb0983ddd83e2590d000381bd4a13e2b3129  Manifest.json
634e5166d0d507203e92af17f84b0ea1f7f058c2b13ac4446dd1eea2e349aa58  data.unity3d.vdelta
b7024227590ef50cb2fddecd03e8afbc635d3ebd9f4ff6cbcd84e8a140305e93  Assembly-CSharp.dll.vdelta
```

These checks identify the expected files. The BAT is unsigned. Download it from the project’s release page and review the [source](Source/) if you want to inspect its behavior.

## Manual archive

The [manual patch](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases/download/v1.0.0-G-F/Vivi_EN_Manual_v1.0.0.7z) contains two complete replacement files. Check the archive before extracting it with `Get-FileHash .\Vivi_EN_Manual_v1.0.0.7z -Algorithm SHA256`.

```text
57e45935d701fb25e90c1f63b65c2783f86c1e22d180208bca3678ebb1affeed  Vivi_EN_Manual_v1.0.0.7z
```

## Recovery

**Manual installation** — Restore your own copies of the two original files. The manual archive does not create a backup.

**BAT installation** — Close the game. Run the installer, select **3 — Restore Original Game** and confirm with **Y**. This uses the local backup and leaves your saves in place.

If a replacement fails, the installer attempts to roll back the changes. A power loss or forced shutdown can interrupt recovery. Keep the backup folder, close the game and try the restore option. If it reports a missing or damaged backup, preserve your saves and recover the original files from your own game distribution.

## Reporting a security concern

If you find a security issue, avoid posting private data, exploit details or game files publicly. Use the repository’s private vulnerability reporting option if available. Otherwise, open a brief issue asking the maintainer for a private contact channel.
