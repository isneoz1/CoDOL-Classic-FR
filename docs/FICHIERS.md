# Le contenu de la traduction

[Retour à l'accueil](../README.md) · [Installation](INSTALLATION.md)

Le programme et le zip installent exactement les mêmes fichiers. Aucun d'eux n'est un programme.

| Fichier | Taille | Rôle |
|---|---:|---|
| `TCLS/launcher.ini` | 1 Ko | Indique au lanceur d'utiliser la page française. C'est le seul fichier officiel remplacé. |
| `TCLS/ui/CODClient_fr.swf` | 18,3 Mo | La page du lanceur : 96 images redessinées en français et les lettres accentuées. |
| `TCLS/config/lang_en.ini` | 5 Ko | Les 87 textes du lanceur : boutons, champs, réglages. |
| `TCLS/config/prompt_en.ini` | 8 Ko | Les 85 messages et erreurs du lanceur. |
| `client_shipRetail/patch/codol_english_fr.ff` | 7,5 Mo | Les 12 721 textes du jeu, les sous-titres des vidéos et les polices avec accents. |
| `client_shipRetail/patch/codol_000_fr_ui.ff` | 2,8 Mo | Les pages de menus et d'affichage en partie : leurs textes fixes sont en français, et les textes trop longs rétrécissent. |
| `client_shipRetail/patch/codol_000_fr_postgfx_mp.ff` | 1,4 Mo | Les 48 images affichées pendant les parties, comme les objectifs. |
| `client_shipRetail/patch/codol_000_fr_ui_mp.ff` | 2,4 Mo | Les 76 images des menus : boutons, titres, objets. |
| `main/downloaded_video/FR_Tutorial_…` | 2,1 Mo | Les 7 vignettes des vidéos d'entraînement, sur la page d'accueil. |

Ces mêmes fichiers se trouvent, prêts à copier, dans le dossier [`A-COPIER-DANS-LE-JEU`](../A-COPIER-DANS-LE-JEU).

## Comment ça marche

**Le lanceur** affiche une page d'interface et lit ses textes dans deux tables. La traduction fournit une page et des tables en français, et `launcher.ini` lui dit de les utiliser.

**Le jeu** charge les fichiers de zone placés dans `client_shipRetail\patch`. La traduction en ajoute quatre : textes, interface, images des parties et images des menus. Les vignettes des vidéos sont de simples images, rangées avec celles du jeu. Ils passent avant les textes d'origine, qui restent intacts sur le disque.

**Le programme** copie ces fichiers, contrôle leur empreinte et complète `launcher.ini` sans toucher à vos autres réglages. Son code est dans le dossier [`programme`](../programme).

C'est pour cette raison que la traduction se retire en supprimant ses fichiers, et que les mises à jour officielles continuent de fonctionner.

## Empreintes SHA-256

```text
165f19bd27d567968e644c1562cc04d8e712ef5180e1af7d86afc05ae5e9fefa  TCLS/launcher.ini
9894924cd6baa218ddc1b8ee216635bb54efce3f36203453102563b803e78278  TCLS/ui/CODClient_fr.swf
9924d248ac2d334a930324b5987f0cb58f0a074e7a639ef54e83f52552a8ea7f  TCLS/config/lang_en.ini
d00a0e5db8d8331704060e83e54b28515d23288e8eafecc7fc8f3add4e7b16f8  TCLS/config/prompt_en.ini
bdee4fd7af0aac206d5ca054e09a5e2fa2b84bf07b3f43980780642eed0054b2  client_shipRetail/patch/codol_english_fr.ff
e1f388160b62f2538ab4300848f7d1c55130f92a32afe8ddf3af8fed18e04d71  client_shipRetail/patch/codol_000_fr_ui.ff
e85da7e56d2a7e9820045c0d21b4ca91b332ac8e7d63de9d9c770a21ad2b07c8  client_shipRetail/patch/codol_000_fr_postgfx_mp.ff
62bb528102fc0ff36276918384de19da9f4bf34bf4e043995d9eb882e7d3b9a3  client_shipRetail/patch/codol_000_fr_ui_mp.ff
90afbecf88d6fb98a94717b2c3acc10dbc8b7cea4752988d88fc14a5201edb5f  main/downloaded_video/FR_Tutorial_Gameplay_HUD_thumbnail.tga
1434d52cec3f0e95d67cc25de3042abe640684d25f150751dcc93d5e5815d3cd  main/downloaded_video/FR_Tutorial_Gameplay_Movement_thumbnail.tga
4620d0b224bfb52f6c4892153a4bf4cc43fcc163c3d9dd4f64c13fd3811cdc16  main/downloaded_video/FR_Tutorial_Gameplay_WeaponActions_thumbnail.tga
d7d2263062ef4c5af94b20bf22b591e83118efb29921e4371f0ae78203153b11  main/downloaded_video/FR_Tutorial_Gameplay_ADS_thumbnail.tga
15ebcb6430f0cc88e54001fe2f9b1229f5f3cd38fbb9c7b3b9cd88093286b2c0  main/downloaded_video/FR_Tutorial_Gameplay_Equipment_thumbnail.tga
a8a5a7f5aae0355dea166c3e2bfdedb4118c8605ab953266c459f4dd3744ca26  main/downloaded_video/FR_Tutorial_Gameplay_Killcam_thumbnail.tga
72b6aa3da87818f5d3fbd492ab0ed20349f0fadfc079c4f19ed104db75d99349  main/downloaded_video/FR_Tutorial_Gameplay_Killstreaks_thumbnail.tga
```
