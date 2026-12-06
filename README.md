# WILD FRONTIER

Jeu d'action-survie en 3D stylisée dans une version fictive de Madagascar, mêlant forteresses, exploration et créatures. La V1 est solo et hors ligne ; le multijoueur est volontairement reporté.

## État du prototype

La branche `dev` contient maintenant une première tranche jouable générée dans Unity :
- environnement de 300 × 300 m, forteresse, tours, porte, barricades, postes extérieurs et chemins ;
- exploration de forêt, désert, rivière/cascade, aéroport abandonné, ruines et lieux malagasy ;
- combat à la troisième personne, ennemis à rôles distincts, vagues de siège et défense automatisée ;
- trois compagnons, ordres tactiles, rappel automatique et réanimation du joueur par le gardien ;
- PNJ, gardes, évacuation pendant les sièges, marchand et ingénieur ;
- caches persistantes, artefacts, inventaire de survie, bandages et sauvegarde locale ;
- réglages de difficulté/sensibilité et profil de performance Android ;
- génération automatique de la scène avant le build Android et outil de validation dans l'éditeur.

**État réel :** le code et les outils de préparation sont présents sur `dev`, mais la compilation Unity, la génération de l'APK et le test sur téléphone restent à effectuer. Ce n'est pas encore une V1 validée.

## Ouvrir le projet

1. Installer **Unity 2022.3.20f1** avec le module **Android Build Support**, Android SDK & NDK Tools et OpenJDK via Unity Hub.
2. Cloner ce dépôt ou télécharger la branche `dev`.
3. Dans Unity Hub, choisir **Add project from disk** et sélectionner le dossier du dépôt.
4. Laisser Unity importer les assets et installer le package uGUI.
5. Dans Unity, utiliser le menu **Wild Frontier → Build First Playable Test Scene**.
6. Lancer **Wild Frontier → Validate First Playable Scene** et corriger toute erreur.
7. Ouvrir `Assets/WildFrontier/Scenes/Prototype_Area.unity`, puis lancer Play.
8. Pour le build cloud, suivre `docs/ANDROID_CLOUD_BUILD.md` ; la scène est aussi régénérée automatiquement avant un build Android.

## Commandes du prototype

- Joystick à gauche : déplacement relatif à la caméra.
- Glissement sur la partie droite : rotation de la caméra.
- Bouton Sprint : courir tant qu'il est maintenu.

## Prochaine étape

Compiler et tester la scène de déplacement, corriger les problèmes constatés, puis construire le premier environnement jouable compact autour de Tana. Les ennemis et compagnons du prototype actif utilisent des CharacterController et ne nécessitent pas de NavMesh. Deux scripts de navigation NavMesh optionnels sont conservés séparément et ne sont pas utilisés par le générateur de scène.

## Périmètre V1

Voir [docs/V1_SCOPE.md](docs/V1_SCOPE.md), [docs/MOBILE_CONTROLS_SETUP.md](docs/MOBILE_CONTROLS_SETUP.md) et [docs/AI_AND_COMBAT_SETUP.md](docs/AI_AND_COMBAT_SETUP.md).
