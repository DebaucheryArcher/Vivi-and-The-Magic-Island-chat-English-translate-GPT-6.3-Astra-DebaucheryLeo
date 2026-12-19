# Windows installer source

Players can [download the BAT directly](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases/download/v1.0.0/Vivi_EN_Online.bat). This folder is for reviewing or rebuilding it.

| File | Responsibility |
| --- | --- |
| [Menu.bat.in](Online/Menu.bat.in) | Menu, update check and Windows PowerShell entry point |
| [OnlineEngine.cs](Online/OnlineEngine.cs) | Download, game checks, backups, installation and rollback |
| [ViviDelta.cs](ViviDelta.cs) | Reading the original Unity bundle and applying the two binary patches |
| [BuildOnline.js](BuildOnline.js) | Combines the source files into one BAT with Windows line endings |

## Rebuild

With Node.js installed, run this from the repository root.

```sh
node Source/BuildOnline.js
```

The output is `Source/dist/Vivi_EN_Online.bat`. The build requires no game files or third-party packages. Compare the output with the [published SHA-256](../SECURITY.md#sha-256-for-v100). Node.js is only needed to rebuild the installer.

The two patch files and their manifest are distributed separately through [Releases](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases).
