# WILD FRONTIER

WILD FRONTIER est conçu comme un jeu 3D **multijoueur open world RPG / RP**, dans un univers fictif inspiré de Madagascar. Le cœur du jeu est un monde partagé où les joueurs peuvent explorer librement, se rencontrer, coopérer, commercer, construire leur réputation et participer à des événements vivants.

## Direction du jeu

- Monde persistant partagé et synchronisation des joueurs en temps réel.
- Liberté de progression : aucun chapitre ni campagne solo obligatoire.
- Activités libres et répétables : exploration, métiers, collecte, artisanat, commerce, défense, courses et coopération.
- Événements dynamiques, mystères et zones dangereuses intégrés au monde, sans imposer une histoire linéaire.
- Montures et transports prévus : chevaux, charrettes, voitures et motos.
- Sauvegarde persistante des personnages, inventaires, propriétés et états du monde côté serveur.

## État technique vérifié sur la branche `dev`

La branche contient un prototype Unity local avec notamment :
- une zone de test, une forteresse et plusieurs environnements ;
- déplacement à la troisième personne et contrôles tactiles ;
- combat, créatures, compagnons, PNJ et interactions ;
- inventaire de survie, carte, transports expérimentaux et systèmes de progression locaux.

**Limite importante :** le dépôt ne contient pas encore de système multijoueur opérationnel ni de serveur persistant vérifié. Le prototype actuel reste local/hors ligne. La compilation Unity, la génération de l'APK et les tests sur téléphone restent à effectuer. Les fonctionnalités listées comme direction du jeu ne doivent pas être considérées comme déjà implémentées.

## Priorités de développement

1. Stabiliser le prototype Unity et les contrôles Android.
2. Faire de la survie une boucle jouable complète : faim, soif, fatigue, blessures, soins, ressources et gestion du poids.
3. Ajouter abris, feu, cuisine, eau potable, repos et météo/exposition.
4. Améliorer les menaces, leur perception, leur recherche, la poursuite et les possibilités de fuite.
5. Équilibrer la tension avec de vrais moments de calme et de récupération.
6. Valider la boucle survival sur Android.
7. Ensuite seulement, mettre en place le réseau, les sessions, la synchronisation autoritaire et la persistance serveur.

## Ouvrir le projet

1. Installer Unity 2022.3.20f1 avec Android Build Support, Android SDK & NDK Tools et OpenJDK via Unity Hub.
2. Cloner le dépôt et sélectionner la branche `dev`.
3. Ajouter le dossier du dépôt dans Unity Hub.
4. Laisser Unity importer les assets et installer les packages.
5. Utiliser le menu **Wild Frontier → Build First Playable Test Scene**.
6. Utiliser **Wild Frontier → Validate First Playable Scene** et corriger les erreurs.
7. Ouvrir `Assets/WildFrontier/Scenes/Prototype_Area.unity` et lancer Play.

Voir `docs/V1_SCOPE.md` pour le périmètre multijoueur cible.
