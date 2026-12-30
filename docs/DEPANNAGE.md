# Guide de dépannage

[Retour à l'accueil](../README.md) · [Installation](INSTALLATION.md)

## Windows a protégé votre ordinateur

Ce message apparaît pour les programmes peu connus et sans signature payante. Cliquez sur **Informations complémentaires**, puis sur **Exécuter quand même**.

Sur certains PC neufs, le « Contrôle intelligent des applications » de Windows bloque ces programmes sans proposer de les ouvrir. Dans ce cas, [installez la traduction à la main](INSTALLATION.md#installer-à-la-main) : le zip ne contient aucun programme.

## Mon navigateur bloque le téléchargement

Edge peut dire que le fichier n'est pas souvent téléchargé. Passez la souris sur le fichier dans la liste des téléchargements, cliquez sur **…**, puis sur **Conserver**, **Afficher plus** et **Conserver quand même**.

## Le programme ne trouve pas mon jeu

Cliquez sur **Je l'ai déjà : choisir son dossier** et sélectionnez le dossier qui contient `CODOLLauncher.exe`. Si le jeu est sur un disque externe, branchez-le d'abord.

## Le programme attend toujours le lanceur officiel

- Le téléchargement doit être terminé, et le fichier rester un `.zip`.
- S'il n'est ni dans **Téléchargements** ni sur le **Bureau**, cliquez sur **Le fichier est rangé ailleurs : le choisir**.
- Un ancien lanceur n'est pas accepté : téléchargez-le à nouveau sur le [site officiel](https://codol.kewkew.org/download).

## Rien n'a changé après une installation à la main

Les fichiers ne sont pas au bon endroit. À partir du dossier qui contient `CODOLLauncher.exe`, ces deux fichiers doivent exister :

```text
TCLS\ui\CODClient_fr.swf
client_shipRetail\patch\codol_english_fr.ff
```

S'ils sont dans un sous-dossier comme `CoDOL-Classic-FR\TCLS`, déplacez `TCLS`, `client_shipRetail` et `main` d'un niveau vers le haut. Le plus simple reste d'ouvrir [CoDOL-Classic-FR.exe](https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest/download/CoDOL-Classic-FR.exe) : il répare l'installation.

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

Vous avez une ancienne version de la traduction : 1.0.0, ou 1.0.1 avec le jeu r50 ou plus récent. Le jeu s'arrête avec le message `Exceeded limit of 7100 'image' assets`. Installez [la dernière version](https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest) : le problème est corrigé depuis la 1.1.0.

## Que fait le bouton CHECK FILES du lanceur ?

Il veut dire « Vérifier les fichiers ». Le lanceur compare les fichiers officiels du jeu et télécharge à nouveau ceux qui sont abîmés. Si le jeu est en anglais ensuite, ouvrez-le avec le raccourci **Call of Duty Online FR** : la traduction est remise en place.

## Le jeu ne démarre plus

1. Fermez tout, puis [retirez la traduction](INSTALLATION.md#désinstaller).
2. Relancez le jeu.

Si le problème continue, il ne vient pas de la traduction. Les messages du lanceur donnent la cause : le dossier du jeu contient par exemple des lettres spéciales, ou un antivirus bloque un fichier. Le lanceur conseille un dossier simple comme `C:\Games\CoDOL`.

Si le jeu redémarre sans la traduction, [ouvrez un ticket](https://github.com/isneoz1/CoDOL-Classic-FR/issues/new/choose) en précisant la version du jeu affichée dans le lanceur.

## Mon antivirus affiche une alerte

Vérifiez que le fichier vient de [la page officielle de ce projet](https://github.com/isneoz1/CoDOL-Classic-FR/releases/latest), puis comparez son [empreinte](INSTALLATION.md#vérifier-le-téléchargement). Le [code du programme](../programme) est public. Si votre antivirus le refuse toujours, [installez la traduction à la main](INSTALLATION.md#installer-à-la-main) avec le zip, qui ne contient aucun programme.

## Demander de l'aide

[Ouvrez un ticket](https://github.com/isneoz1/CoDOL-Classic-FR/issues/new/choose). Une capture d'écran aide beaucoup : masquez d'abord votre nom de compte.
