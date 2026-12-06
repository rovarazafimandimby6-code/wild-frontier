# WILD FRONTIER — Profil de validation Android

## Cible matérielle

Profil conservateur prévu pour les téléphones Android d'entrée de gamme, dont un appareil avec 4 Go de RAM :
- Unity 2022.3.20f1, Android Build Support, SDK/NDK et OpenJDK Unity.
- Identifiant d'application : `com.wildfrontier.survival` ; orientation paysage ; architecture ARM64 ; Android minimum API 23.
- Cible initiale : 30 FPS ; aucune promesse de 30 FPS constants avant mesure.
- Ombres dures à basse résolution, distance d'ombre limitée à 32 m.
- Une lumière pixelisée au maximum, anticrénelage désactivé, filtrage anisotrope désactivé.
- Simulation distante réduite : ennemis à plus de 125 m, gardes à plus de 90 m et civils à plus de 95 m sont mis en veille hors siège actif.
- Nombre d'ennemis de siège plafonné à 16 ; six nouveaux ennemis au maximum par vague.

## Préparation du build cloud

Le callback éditeur `AndroidBuildBootstrap` génère la scène `Prototype_Area.unity` et l'inscrit dans Build Settings avant une compilation Android. La génération dépend toujours de la réussite de la compilation C# de l'éditeur.

Le workflow GitHub Actions `.github/workflows/unity-android.yml` nécessite le secret `UNITY_LICENSE` contenant une licence Unity valide. Aucun secret ni mot de passe ne doit être ajouté au dépôt.

## Contrôles à effectuer dans Unity

1. Ouvrir le projet avec Unity 2022.3.20f1 et attendre la fin de l'import.
2. Lancer **Wild Frontier → Build First Playable Test Scene**.
3. Lancer **Wild Frontier → Validate First Playable Scene**.
4. Corriger toute erreur rouge de compilation ou de validation avant de construire.
5. Passer la plateforme sur Android, choisir ARM64 et vérifier l'orientation paysage.
6. Lancer le workflow Actions sur la branche `dev`, puis installer l'APK de l'artefact sur le téléphone.

## Test sur téléphone

- Démarrage à froid et chargement de la scène.
- Déplacement, caméra, sprint, attaque et quatre ordres d'escouade.
- Éloignement puis retour des compagnons ; réanimation par le gardien.
- Ramassage des rations, eau, tissu et herbes ; fabrication et utilisation d'un bandage.
- Une vague de siège complète, destruction/réparation, tourelles et évacuation.
- Exploration de la forêt, du désert, de l'aéroport, des ruines et des points malagasy.
- Pause/reprise d'application, fermeture forcée et restauration de la position.
- Mesurer FPS moyen/minimum, mémoire, chauffe après 15 et 30 minutes, temps de chargement et crashs.

## Critères de validation

Ne déclarer la V1 validée qu'après :
- zéro erreur C# et zéro référence manquante dans la scène ;
- installation et démarrage de l'APK sur l'appareil cible ;
- contrôles tactiles fonctionnels ;
- sauvegarde et reprise confirmées ;
- stabilité lors de plusieurs vagues et d'une session prolongée.

**État actuel :** profil et scripts de préparation ajoutés ; compilation Unity, APK, mesures FPS/RAM/chauffe et test sur appareil non encore réalisés.