# Guide d'installation

[Retour à l'accueil](../README.md) · [Dépannage](DEPANNAGE.md)

## Avant de commencer

- [CoDOL Classic](https://codol.kewkew.org/download) doit être installé, et le lanceur doit avoir terminé le téléchargement du jeu.
- Repérez le **dossier du jeu** : c'est celui qui contient `CODOLLauncher.exe`. Si vous avez un raccourci, faites un clic droit dessus, puis choisissez **Ouvrir l'emplacement du fichier**.

## Installer

1. **Fermez le jeu et le lanceur.**
2. **Téléchargez** [CoDOL-Classic-FR.zip](https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest/download/CoDOL-Classic-FR.zip).
3. **Ouvrez le zip** d'un double-clic. Vous voyez deux dossiers, `TCLS` et `client_shipRetail`, et un fichier `LISEZMOI-FR.txt`.
4. **Sélectionnez tout** avec `Ctrl` + `A`, puis copiez avec `Ctrl` + `C`.
5. **Ouvrez le dossier du jeu** et collez avec `Ctrl` + `V`.
6. Windows signale qu'un fichier existe déjà : choisissez **Remplacer le fichier dans la destination**. Il s'agit de `launcher.ini`. Si Windows demande une autorisation d'administrateur, acceptez.

> **Important :** les dossiers `TCLS` et `client_shipRetail` du zip doivent se fondre avec ceux du jeu. Si vous obtenez un nouveau dossier `CoDOL-Classic-FR` à l'intérieur du dossier du jeu, son contenu doit être remonté d'un niveau.

## Vérifier

Ouvrez `CODOLLauncher.exe`. La page de connexion doit ressembler à ceci, avec la case **Français** cochée en haut à droite :

<p align="center"><img src="../images/lanceur-connexion.jpg" width="820" alt="Page de connexion du lanceur en français"></p>

Connectez-vous et lancez le jeu : les menus sont en français.

## Installer une nouvelle version

Recommencez les mêmes étapes avec le nouveau zip. Il n'est pas nécessaire de retirer l'ancienne version.

## Désinstaller

1. Fermez le jeu et le lanceur.
2. Supprimez ces sept fichiers dans le dossier du jeu :

```text
TCLS\ui\CODClient_fr.swf
TCLS\config\lang_en.ini
TCLS\config\prompt_en.ini
client_shipRetail\patch\codol_english_fr.ff
client_shipRetail\patch\codol_000_fr_ui.ff
client_shipRetail\patch\codol_000_fr_postgfx_mp.ff
client_shipRetail\patch\codol_000_fr_ui_mp.ff
```

3. Ouvrez `TCLS\launcher.ini` avec le Bloc-notes et gardez seulement ces deux lignes :

```ini
[server]
url=https://codol.kewkew.org
```

Le lanceur et le jeu reviennent en anglais.

## Vérifier le téléchargement

Cette étape est facultative. Dans le dossier où se trouve le zip, ouvrez PowerShell et tapez :

```powershell
Get-FileHash CoDOL-Classic-FR.zip
```

Le résultat doit être identique à la première ligne du fichier `SHA256SUMS.txt` publié avec [la dernière version](https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest). Les majuscules et les minuscules ne comptent pas.
