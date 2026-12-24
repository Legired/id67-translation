# Initial D Arcade Stage 7 AAX and 6 AA: English + French

Fan translation of **Initial D Arcade Stage 7 AAX** (SBYD) and **Initial D Arcade Stage 6 AA** (SBUU), into **English** and **French**: menus, dialogues, messages, speech bubbles and images.

**No game file is shared here, and no .exe.** You need your own copy of the game. The installer changes your files on your PC, including the .exe, and it only contains the differences.

## Install
1. Close the game, then download the zip for your game and language from [Releases](../../releases) and unzip it.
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

1. Ferme le jeu, télécharge le zip de ton jeu et de ta langue dans les [Releases](../../releases) et dézippe-le.
2. Copie le dossier obtenu dans le dossier du jeu (celui qui contient `data`).
3. Double-clique sur `Installer.bat` et attends une minute environ.

`Desinstaller.bat` remet le jeu d'origine. Il faut le jeu japonais d'origine avec son exécutable **déchiffré** (dump), sans autre patch de traduction.

## Not seen in game yet
Online battles, events, tag battles, shop and tuning, license renewal: they need a network, a card or two cabinets. Text lengths there were only checked by calculation.

## How it works
| Path | What |
|---|---|
| `installateur/moteur.cs` | The installer itself, readable source, compiled on your PC by Windows |
| `installateur/fabriquer.py` | Builds `traduction.dat`: the differences between the original game and the translated one |
| `installateur/paquets.py` | Builds the zip to download |
| `traductions/id7`, `traductions/id6`, `glossaire.tsv` | Our translations (English and French), without the Japanese source |
| `outils/xaf.py` | Reads the game's `.xaf` archives |

The translation tools come from [id8-translation](https://github.com/Legired/id8-translation).
