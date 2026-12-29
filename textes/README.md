# Les textes de la traduction

[Retour à l'accueil](../README.md) · [Participer](../.github/CONTRIBUTING.md) · [Glossaire](GLOSSAIRE.md)

Ces tableaux contiennent tous les textes français. GitHub les affiche avec un champ de recherche : ouvrez un fichier, puis tapez un mot.

## Le jeu

| Fichier | Textes | Contenu |
|---|---:|---|
| [interface.csv](jeu/interface.csv) | 5 056 | Menus, réglages, inventaire et boutique |
| [parties.csv](jeu/parties.csv) | 1 317 | Messages pendant une partie, modes de jeu et séries d'éliminations |
| [armes-et-atouts.csv](jeu/armes-et-atouts.csv) | 1 087 | Armes, accessoires et atouts |
| [defis-et-grades.csv](jeu/defis-et-grades.csv) | 1 057 | Défis, grades et cartes de joueur |
| [zombies.csv](jeu/zombies.csv) | 624 | Mode Zombies |
| [cooperation.csv](jeu/cooperation.csv) | 1 045 | Coopération, missions et entraînement |
| [sous-titres.csv](jeu/sous-titres.csv) | 2 477 | Dialogues, sous-titres des vidéos et astuces |

## Le lanceur

| Fichier | Textes | Contenu |
|---|---:|---|
| [textes.csv](lanceur/textes.csv) | 87 | Boutons, champs et réglages |
| [messages.csv](lanceur/messages.csv) | 85 | Messages et erreurs |

## Corriger un texte

1. Ouvrez le fichier, puis cliquez sur le crayon.
2. Modifiez seulement la colonne `francais`.
3. Cliquez sur **Commit changes**, puis **Propose changes**.

La correction est ajoutée au jeu dans la version suivante.

## Les codes à garder

| Code | Rôle |
|---|---|
| `^1` à `^9` | Couleur du texte qui suit |
| `&&1`, `&&2`, `%d`, `%s`, `$$$` | Remplacé par un nombre, un nom ou un fichier |
| `[{+activate}]` | Remplacé par la touche du joueur |
| `\n` | Retour à la ligne |
