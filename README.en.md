<p align="center"><a href="https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest"><img src="images/banniere.jpg" width="100%" alt="CoDOL Classic in French: the launcher and the game"></a></p>

<h1 align="center">CoDOL Classic in French</h1>

<p align="center"><b>The French translation of Call of Duty Online: both the launcher and the game.</b><br>12,663 texts and 236 images translated. Free, with no program to install.<br>Created by <b>NeoZ</b>.</p>

<p align="center"><a href="https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest/download/CoDOL-Classic-FR.zip"><img src="images/telecharger.png" width="430" alt="Download the French translation"></a><br><sub>35 MB zip · Windows · tested with game 1.1.1.13-r49 and launcher 2.0.0</sub></p>

<p align="center"><a href="README.md">Français</a> · <a href="docs/INSTALLATION.md">Full guide (French)</a> · <a href="https://github.com/isneoz1/CoDOL-Classic-FR/issues/new/choose">Report a problem</a></p>

This repository contains the French version only.

## Install

You need [CoDOL Classic](https://codol.kewkew.org/download) installed first. Let its launcher finish downloading the game.

1. **Close** the game and the launcher.
2. **Open the zip** and copy everything inside it into the game folder, the one that contains `CODOLLauncher.exe`. Accept to replace `launcher.ini`.
3. **Start `CODOLLauncher.exe`**. The **Français** box at the top right must be ticked.

## Screenshots

<p align="center"><img src="images/avant-apres.jpg" width="100%" alt="The launcher before and after the translation"></p>

<table>
<tr>
<td width="50%"><a href="images/lanceur-connexion.jpg"><img src="images/lanceur-connexion.jpg" alt="Launcher: sign in"></a><br><sub><b>Launcher: sign in</b></sub></td>
<td width="50%"><a href="images/lanceur-serveurs.jpg"><img src="images/lanceur-serveurs.jpg" alt="Launcher: server choice"></a><br><sub><b>Launcher: server choice</b></sub></td>
</tr>
<tr>
<td width="50%"><a href="images/jeu-modes.jpg"><img src="images/jeu-modes.jpg" alt="Game: mode choice"></a><br><sub><b>Game: mode choice</b></sub></td>
<td width="50%"><a href="images/jeu-partie.jpg"><img src="images/jeu-partie.jpg" alt="Game: during a match"></a><br><sub><b>Game: during a match</b></sub></td>
</tr>
<tr>
<td width="50%"><a href="images/lanceur-mise-a-jour.jpg"><img src="images/lanceur-mise-a-jour.jpg" alt="Launcher: update"></a><br><sub><b>Launcher: update</b></sub></td>
<td width="50%"><a href="images/lanceur-reglages.jpg"><img src="images/lanceur-reglages.jpg" alt="Launcher: settings"></a><br><sub><b>Launcher: settings</b></sub></td>
</tr>
</table>

## What is translated

| Part | Count |
|---|---:|
| Game texts: menus, weapons, perks, challenges, ranks, Zombies, co-op, subtitles | 12,663 |
| Fixed texts inside the game's interface pages | 167 |
| Launcher texts and messages | 172 |
| Redrawn images, 140 in the game and 96 in the launcher | 236 |

Still not in French: character voices (Chinese), a few windows added by CoDOL Classic (server list, mods, downloads, console), server news, the start-up logo video, some Zombies images and signs inside the maps.

## Is it safe?

The zip contains texts, images and interface pages. There is no `.exe`, no `.dll` and no script to run. No official file is modified except `launcher.ini`, a small text file. Seven files are added next to the originals. Checksums are in [SHA256SUMS.txt](SHA256SUMS.txt).

## Remove

Delete the seven added files listed in the [guide](docs/INSTALLATION.md#désinstaller), then keep only these two lines in `TCLS\launcher.ini`:

```ini
[server]
url=https://codol.kewkew.org
```

## Legal

Free, unofficial fan project. Not affiliated with Activision, Tencent or the CoDOL Classic team. Call of Duty is a trademark of Activision Publishing, Inc. The game's interface, artwork and names belong to their owners. The French texts are shared under [CC BY-NC 4.0](LICENSE.md).
