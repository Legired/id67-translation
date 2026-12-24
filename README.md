# Initial D Arcade Stage 7 AAX and 6 AA: English + French

Fan translation of **Initial D Arcade Stage 7 AAX** (SBYD) and **Initial D Arcade Stage 6 AA** (SBUU), into **English** and **French**: menus, dialogues, messages, speech bubbles and images.

**No game file is shared here, and no .exe.** You need your own copy of the game. The installer changes your files on your PC, including the .exe, and it only contains the differences.

> The translation is still being checked in game. The downloads will appear in [Releases](../../releases).

## Install
1. Close the game and unzip the package for your game and language.
2. Copy the unzipped folder into the game folder (the one that contains `data`).
3. Double-click `Install.bat`. It takes about a minute.

Nothing to install first: it uses PowerShell, which is part of Windows. `Uninstall.bat` puts the original game back. Your original files stay in `sauvegarde-traduction` until then.

You need the original Japanese game with its **decrypted** executable (dump), without another translation patch. The installer checks everything before changing anything, and stops if a file is not the expected one. The .exe can have any name.

| Game | Executable size | SHA-1 |
|---|---|---|
| Initial D 7 | 22,761,472 bytes | `33bfb92b6843bf669f67c060b7f0fb8255e4f61d` |
| Initial D 6 | 22,220,800 bytes | `2712e4c132f64746a335ab1d81c227f0b5abdb3e` |

An .exe of the same size with other small patches also works, if they don't touch the translated places. Free space needed: about 1.4 GB for Initial D 7, 1 GB for Initial D 6.

## Français
Traduction de **Initial D 7** et **Initial D 6** en **français** et en **anglais**. Aucun fichier du jeu ni aucun .exe n'est partagé : l'installateur modifie ton propre jeu.

1. Ferme le jeu et dézippe le paquet de ton jeu et de ta langue.
2. Copie le dossier obtenu dans le dossier du jeu (celui qui contient `data`).
3. Double-clique sur `Installer.bat` et attends une minute environ.

`Desinstaller.bat` remet le jeu d'origine. Il faut le jeu japonais d'origine avec son exécutable **déchiffré** (dump), sans autre patch de traduction.

## How it works
| Path | What |
|---|---|
| `installateur/moteur.cs` | The installer itself, readable source, compiled on your PC by Windows |
| `installateur/fabriquer.py` | Builds `traduction.dat`: the differences between the original game and the translated one |
| `installateur/paquets.py` | Builds the zip to download |
| `outils/xaf.py` | Reads the game's `.xaf` archives |

The translation tools come from [id8-translation](https://github.com/Legired/id8-translation).
