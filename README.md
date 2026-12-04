# WILD FRONTIER

Jeu d'action-survie en 3D stylisée dans une version fictive de Madagascar, mêlant forteresses, exploration et créatures. La V1 est solo et hors ligne ; le multijoueur est volontairement reporté.

## État du prototype

La branche `dev` contient les premières fondations techniques :
- déplacement à la troisième personne ;
- caméra avec collision ;
- commandes tactiles Android (joystick, regard caméra, sprint) ;
- composant de santé ;
- comportement de poursuite/attaque pour les créatures ;
- suivi en formation pour les compagnons ;
- générateur de scène de test dans l'éditeur Unity.

Ces éléments sont une base de développement. Ils ne constituent pas encore un jeu complet et n'ont pas encore été compilés ou testés sur un appareil Android.

## Ouvrir le projet

1. Installer **Unity 2022.3.20f1** avec le module **Android Build Support**, Android SDK & NDK Tools et OpenJDK via Unity Hub.
2. Cloner ce dépôt ou télécharger la branche `dev`.
3. Dans Unity Hub, choisir **Add project from disk** et sélectionner le dossier du dépôt.
4. Laisser Unity importer les assets et installer le package uGUI.
5. Dans Unity, utiliser le menu **Wild Frontier → Build First Playable Test Scene**.
6. Ouvrir `Assets/WildFrontier/Scenes/Prototype_Area.unity`, puis lancer Play.
7. Tester les contrôles tactiles sur un téléphone Android après configuration de la plateforme Android.

## Commandes du prototype

- Joystick à gauche : déplacement relatif à la caméra.
- Glissement sur la partie droite : rotation de la caméra.
- Bouton Sprint : courir tant qu'il est maintenu.

## Prochaine étape

Compiler et tester la scène de déplacement, corriger les problèmes constatés, puis construire le premier environnement jouable compact autour de Tana. Les ennemis et compagnons du prototype actif utilisent des CharacterController et ne nécessitent pas de NavMesh. Deux scripts de navigation NavMesh optionnels sont conservés séparément et ne sont pas utilisés par le générateur de scène.

## Périmètre V1

Voir [docs/V1_SCOPE.md](docs/V1_SCOPE.md), [docs/MOBILE_CONTROLS_SETUP.md](docs/MOBILE_CONTROLS_SETUP.md) et [docs/AI_AND_COMBAT_SETUP.md](docs/AI_AND_COMBAT_SETUP.md).
