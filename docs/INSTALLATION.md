# Guide d'installation

[Retour à l'accueil](../README.md) · [Dépannage](DEPANNAGE.md)

## Avec le programme

C'est la méthode conseillée.

1. Téléchargez [CoDOL-Classic-FR.exe](https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest/download/CoDOL-Classic-FR.exe) et ouvrez-le.
2. Si Windows affiche « Windows a protégé votre ordinateur », cliquez sur **Informations complémentaires**, puis sur **Exécuter quand même**.
3. Le programme cherche le jeu sur vos disques. Quand il l'a trouvé, cliquez sur **INSTALLER ET JOUER**.

Si le jeu ou son lanceur est ouvert, le programme propose de le fermer. Si le jeu se trouve dans un dossier protégé, comme `Program Files`, Windows demande votre accord : cliquez sur **Oui**.

### Le jeu n'est pas encore sur votre PC

<p align="center"><img src="../images/programme-nouveau.jpg" width="640" alt="Le jeu n'est pas encore sur ce PC, un seul bouton : Installer le jeu en français"></p>

1. Cliquez sur **INSTALLER LE JEU EN FRANÇAIS**. Le site officiel s'ouvre dans votre navigateur.
2. Cliquez sur **Create account** et créez votre compte gratuit. Si vous en avez déjà un, cliquez sur **Sign in**.
3. Cliquez sur **Download launcher**. N'ouvrez pas le fichier : le programme le reconnaît quand il arrive, vérifie son empreinte et installe le lanceur.
4. Le lanceur s'ouvre en français. Connectez-vous avec votre compte et laissez-le télécharger le jeu, environ 9 Go.

### Ensuite

Ouvrez le jeu avec le raccourci **Call of Duty Online FR** du Bureau. À chaque ouverture, il vérifie la traduction, la répare ou la met à jour si besoin, puis lance le jeu.

## Installer à la main

- [CoDOL Classic](https://codol.kewkew.org/download) doit être installé, et le lanceur doit avoir terminé le téléchargement du jeu.
- Repérez le **dossier du jeu** : c'est celui qui contient `CODOLLauncher.exe`. Si vous avez un raccourci, faites un clic droit dessus, puis choisissez **Ouvrir l'emplacement du fichier**.

1. **Fermez le jeu et le lanceur.**
2. **Téléchargez** [CoDOL-Classic-FR.zip](https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest/download/CoDOL-Classic-FR.zip).
3. **Ouvrez le zip** d'un double-clic. Vous voyez trois dossiers, `TCLS`, `client_shipRetail` et `main`, et un fichier `LISEZMOI-FR.txt`.
4. **Sélectionnez tout** avec `Ctrl` + `A`, puis copiez avec `Ctrl` + `C`.
5. **Ouvrez le dossier du jeu** et collez avec `Ctrl` + `V`.
6. Windows signale qu'un fichier existe déjà : choisissez **Remplacer le fichier dans la destination**. Il s'agit de `launcher.ini`. Si Windows demande une autorisation d'administrateur, acceptez.

> **Important :** les trois dossiers du zip doivent se fondre avec ceux du jeu. Si vous obtenez un nouveau dossier `CoDOL-Classic-FR` à l'intérieur du dossier du jeu, son contenu doit être remonté d'un niveau.

## Vérifier

Ouvrez `CODOLLauncher.exe`. La page de connexion doit ressembler à ceci, avec la case **Français** cochée en haut à droite :

<p align="center"><img src="../images/lanceur-connexion.jpg" width="820" alt="Page de connexion du lanceur en français"></p>

Connectez-vous et lancez le jeu : les menus sont en français.

## Installer une nouvelle version

Le raccourci **Call of Duty Online FR** le fait tout seul. À la main, recommencez les mêmes étapes avec le nouveau zip : il n'est pas nécessaire de retirer l'ancienne version.

## Désinstaller

Avec le programme : ouvrez **CoDOL-Classic-FR.exe**, puis cliquez sur **Retirer le français et remettre le jeu d'origine**.

À la main :

1. Fermez le jeu et le lanceur.
2. Supprimez ces fichiers dans le dossier du jeu :

```text
TCLS\ui\CODClient_fr.swf
TCLS\config\lang_en.ini
TCLS\config\prompt_en.ini
client_shipRetail\patch\codol_english_fr.ff
client_shipRetail\patch\codol_000_fr_ui.ff
client_shipRetail\patch\codol_000_fr_postgfx_mp.ff
client_shipRetail\patch\codol_000_fr_ui_mp.ff
main\downloaded_video\FR_Tutorial_...  (les sept fichiers qui commencent ainsi)
```

3. Ouvrez `TCLS\launcher.ini` avec le Bloc-notes et gardez seulement ces deux lignes :

```ini
[server]
url=https://codol.kewkew.org
```

Le lanceur et le jeu reviennent en anglais.

## Vérifier le téléchargement

Cette étape est facultative. Dans le dossier où se trouve le fichier, ouvrez PowerShell et tapez :

```powershell
Get-FileHash CoDOL-Classic-FR.exe
```

Le résultat doit être identique à la première ligne du fichier `SHA256SUMS.txt` publié avec [la dernière version](https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest). Les majuscules et les minuscules ne comptent pas.
