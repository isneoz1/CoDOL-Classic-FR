# Le contenu du zip

[Retour à l'accueil](../README.md) · [Installation](INSTALLATION.md)

Le zip contient sept fichiers de traduction et une notice. Aucun n'est un programme.

| Fichier | Taille | Rôle |
|---|---:|---|
| `TCLS/launcher.ini` | 1 Ko | Indique au lanceur d'utiliser la page française. C'est le seul fichier officiel remplacé. |
| `TCLS/ui/CODClient_fr.swf` | 18,3 Mo | La page du lanceur : 96 images redessinées en français et les lettres accentuées. |
| `TCLS/config/lang_en.ini` | 5 Ko | Les 87 textes du lanceur : boutons, champs, réglages. |
| `TCLS/config/prompt_en.ini` | 8 Ko | Les 85 messages et erreurs du lanceur. |
| `client_shipRetail/patch/codol_english_fr.ff` | 7,5 Mo | Les 12 663 textes du jeu, les sous-titres des vidéos et les polices avec accents. |
| `client_shipRetail/patch/codol_000_fr_ui.ff` | 2,8 Mo | Les pages de menus et d'affichage en partie : leurs textes fixes sont en français, et les textes trop longs rétrécissent. |
| `client_shipRetail/patch/codol_000_fr_postgfx_mp.ff` | 6,8 Mo | Les 140 images du jeu redessinées en français. |

Ces mêmes fichiers se trouvent, prêts à copier, dans le dossier [`A-COPIER-DANS-LE-JEU`](../A-COPIER-DANS-LE-JEU).

## Comment ça marche

**Le lanceur** affiche une page d'interface et lit ses textes dans deux tables. La traduction fournit une page et des tables en français, et `launcher.ini` lui dit de les utiliser.

**Le jeu** charge les fichiers de zone placés dans `client_shipRetail\patch`. La traduction en ajoute trois : textes, interface et images. Ils passent avant les textes d'origine, qui restent intacts sur le disque.

C'est pour cette raison que la traduction se retire en supprimant ses fichiers, et que les mises à jour officielles continuent de fonctionner.

## Empreintes SHA-256

```text
165f19bd27d567968e644c1562cc04d8e712ef5180e1af7d86afc05ae5e9fefa  TCLS/launcher.ini
9894924cd6baa218ddc1b8ee216635bb54efce3f36203453102563b803e78278  TCLS/ui/CODClient_fr.swf
9777247c286ee12a231cfa18541bf70cde05a9b6e976f9988b6f71ecefdf4245  TCLS/config/lang_en.ini
d00a0e5db8d8331704060e83e54b28515d23288e8eafecc7fc8f3add4e7b16f8  TCLS/config/prompt_en.ini
c5c2f0530434853404118c842aa770aed21521ce45a02059279a181ada311f04  client_shipRetail/patch/codol_english_fr.ff
7046b52d1beb8318123f4a917f9db34ca69948a9667d9422ed2712706306578a  client_shipRetail/patch/codol_000_fr_ui.ff
757769a37ebc000ed53508ae2e4c4a803d96d042f9261287363fec6462af7d46  client_shipRetail/patch/codol_000_fr_postgfx_mp.ff
```
