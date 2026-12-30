# Le programme

[Retour à l'accueil](../README.md) · [Le contenu de la traduction](../docs/FICHIERS.md)

Voici tout le code de `CoDOL-Classic-FR.exe`. Il est écrit en C#, commenté en français, et n'utilise que ce qui est déjà présent dans Windows 10 et 11.

| Fichier | Rôle |
|---|---|
| [`Coeur.cs`](Coeur.cs) | Le travail : chercher le jeu, copier et contrôler les fichiers, compléter `launcher.ini`, lire les nouvelles versions |
| [`Programme.cs`](Programme.cs) | Le déroulement de la fenêtre, étape par étape |
| [`Fenetre.xaml`](Fenetre.xaml) | Le dessin de la fenêtre |
| [`app.manifest`](app.manifest) | Indique à Windows que le programme n'a pas besoin des droits d'administrateur |
| [`compiler.bat`](compiler.bat) | Fabrique le programme avec le compilateur fourni dans Windows |

## Ce qu'il fait

1. Il cherche le dossier qui contient `CODOLLauncher.exe`.
2. Il copie les fichiers français, contrôle leur empreinte, puis ajoute deux lignes à `TCLS\\launcher.ini`.
3. Il se range à côté du jeu et crée le raccourci **Call of Duty Online FR**, si la case est cochée.
4. Il ouvre le lanceur officiel, puis se ferme.

Le raccourci lance le même programme avec `--jouer` : il contrôle les fichiers, installe une nouvelle version de la traduction si elle existe, et ouvre le lanceur.

## Ce qu'il ne fait pas

- Il ne demande et ne lit aucun mot de passe.
- Il ne modifie aucun programme du jeu et ne reste pas ouvert pendant la partie.
- Il n'accepte aucun programme venu d'Internet : ses mises à jour contiennent seulement des textes, des images et des pages d'interface, contrôlés par leur empreinte SHA-256.
- Il n'envoie rien. Il lit deux adresses : la page des versions de ce projet et, pour un nouveau joueur, l'empreinte du lanceur sur le site officiel.

## Le compiler vous-même

1. Téléchargez ce dossier.
2. Placez à côté le fichier `CoDOL-Classic-FR.zip` de [la dernière version](https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest).
3. Double-cliquez sur `compiler.bat`.

Le programme obtenu fonctionne de la même façon. Son empreinte est différente, car Windows y inscrit la date de fabrication.

## Options

| Option | Rôle |
|---|---|
| `--jouer` | Contrôler, mettre à jour si besoin, puis ouvrir le jeu |
| `--dossier "C:\\Jeux\\CoDOL"` | Indiquer le dossier du jeu |
| `--silencieux --installer` | Installer sans fenêtre |
| `--silencieux --retirer` | Retirer sans fenêtre |
