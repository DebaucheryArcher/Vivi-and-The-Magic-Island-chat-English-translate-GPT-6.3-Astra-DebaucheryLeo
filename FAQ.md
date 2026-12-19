# Frequently asked questions

[Installation](README.md#installation) · [Recovery](SECURITY.md#recovery) · [Report an issue](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/issues/new)

### Which file do I download?

Choose [the BAT installer](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases/download/v1.0.0/Vivi_EN_Online.bat) for automatic backups or [the 7z archive](https://github.com/DebaucheryArcher/Vivi-and-The-Magic-Island-chat-English-translate-GPT-6.3-Astra-DebaucheryLeo/releases/download/v1.0.0-G-F/Vivi_EN_Manual_v1.0.0.7z) for manual installation. You only need one. The source code archives are for developers.

### Can I switch methods?

Restore your original files first. The BAT cannot recreate a backup of the original files after a manual replacement. See [restoration instructions](README.md#restore-the-original-game).

### Do I need the original game?

Yes. Both methods require the original game. For automatic installation, place the BAT file in the same folder as the game executable and `UnityPlayer.dll`. Keep it outside the folder ending in `_Data`.

### Do I need an internet connection every time I play?

No. The installer needs GitHub for the initial download and update checks. It can reuse a complete `Vivi_EN_Package_v1.0.0` folder next to the BAT. You can play and restore the original game offline. The manual archive includes both replacement files and needs no connection once downloaded.

### Will my progress carry over?

The installer leaves the save folder alone. `Vivi_EN_Backup` contains original game files only. Back up your progress separately if you plan to move or reinstall the game.

### What if the installer reports incompatible game files?

Check that you chose the correct game folder. Other patches or a different build can change the files the installer checks. Try a clean copy of the game in a separate folder and keep your existing copy and saves.

### What if a download fails?

Close the installer. If it reports an invalid package, move `Vivi_EN_Package_v1.0.0` out of the game folder and run option **1** again with an internet connection. Leave `Vivi_EN_Backup` in place.
