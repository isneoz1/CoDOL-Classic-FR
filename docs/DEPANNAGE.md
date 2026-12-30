# Guide de dépannage

[Retour à l'accueil](../README.md) · [Installation](INSTALLATION.md)

## Rien n'a changé

Les fichiers ne sont pas au bon endroit. À partir du dossier qui contient `CODOLLauncher.exe`, ces deux fichiers doivent exister :

```text
TCLS\ui\CODClient_fr.swf
client_shipRetail\patch\codol_english_fr.ff
```

S'ils sont dans un sous-dossier comme `CoDOL-Classic-FR\TCLS`, déplacez `TCLS` et `client_shipRetail` d'un niveau vers le haut.

## Le lanceur est toujours en anglais

`TCLS\launcher.ini` n'a pas été remplacé. Il doit contenir ces lignes :

```ini
[server]
url=https://codol.kewkew.org

[launcher]
swf_en=ui\CODClient_fr.swf
swf_zh=ui\CODClient_fr.swf
```

## Le jeu ou une partie du lanceur est en chinois

La case **Français**, en haut à droite du lanceur, n'est pas cochée. Cochez-la, puis relancez le jeu.

## Quelques textes sont en anglais

C'est normal pour les fenêtres citées dans [Ce qui reste à traduire](../README.md#ce-qui-reste-à-traduire). Si d'autres textes apparaissent en anglais après une mise à jour du jeu, installez la dernière version de la traduction. S'ils restent en anglais, [signalez-les](https://github.com/isneoz1/CoDOL-Classic-FR/issues/new/choose).

## Le lanceur s'affiche mal après une mise à jour officielle

Vérifiez d'abord qu'une [version plus récente de la traduction](https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest) n'est pas disponible. En attendant, vous pouvez garder le jeu en français et remettre le lanceur en anglais : dans `TCLS\launcher.ini`, supprimez la partie `[launcher]` et les deux lignes qui la suivent.

## Le jeu s'arrête en revenant au menu après une partie

Vous avez la version 1.0.0 de la traduction : elle dépassait une limite du jeu, avec le message `Exceeded limit of 7100 'image' assets`. Installez [la dernière version](https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest) par-dessus : le problème est corrigé depuis la 1.0.1.

## Le jeu ne démarre plus

1. Fermez tout, puis [retirez la traduction](INSTALLATION.md#désinstaller).
2. Relancez le jeu.

Si le problème continue, il ne vient pas de la traduction. Les messages du lanceur donnent la cause : le dossier du jeu contient par exemple des lettres spéciales, ou un antivirus bloque un fichier. Le lanceur conseille un dossier simple comme `C:\Games\CoDOL`.

Si le jeu redémarre sans la traduction, [ouvrez un ticket](https://github.com/isneoz1/CoDOL-Classic-FR/issues/new/choose) en précisant la version du jeu affichée dans le lanceur.

## Mon antivirus affiche une alerte

Le zip ne contient aucun programme. Vérifiez que vous l'avez téléchargé depuis [la page officielle de ce projet](https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest), puis comparez son [empreinte](INSTALLATION.md#vérifier-le-téléchargement).

## Demander de l'aide

[Ouvrez un ticket](https://github.com/isneoz1/CoDOL-Classic-FR/issues/new/choose). Une capture d'écran aide beaucoup : masquez d'abord votre nom de compte.
