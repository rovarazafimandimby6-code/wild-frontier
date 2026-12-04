# Compilation Android sans ordinateur personnel

Cette procédure utilise Unity DevOps / Build Automation depuis le navigateur du téléphone. Elle évite de demander une activation locale de Unity Hub pour GameCI.

## État et limites

- Dépôt : `https://github.com/rovarazafimandimby6-code/wild-frontier`
- Branche à compiler : `dev` (ne pas compiler `main`).
- Version du projet : Unity `2022.3.20f1`.
- Cible : Android APK.
- Le dépôt est public ; une connexion Git en lecture seule suffit.
- Unity Personal inclut actuellement un quota DevOps annoncé de 200 minutes de build Windows et 5 Go de stockage par organisation. Le quota et les éventuels coûts additionnels doivent être vérifiés dans le tableau de bord avant de lancer un build.
- Android est pris en charge sur les agents Windows 11 24H2 de Build Automation.
- Aucun build n'est considéré comme réussi tant qu'un résultat vert et un APK téléchargeable ne sont pas visibles dans Build Automation.

## Configuration depuis Android

1. Ouvrir https://cloud.unity.com/ et se connecter avec le même compte Unity.
2. Dans **Development > Products**, ouvrir **DevOps**. Si demandé, créer ou sélectionner un projet Unity Cloud et activer le plan gratuit disponible. Vérifier le quota affiché avant de confirmer.
3. Ouvrir **Build Automation > Settings > Source Control**.
4. Choisir Git / configuration manuelle, puis connecter le dépôt public :
   `https://github.com/rovarazafimandimby6-code/wild-frontier.git`
   Si l'interface demande un fournisseur, choisir GitHub. Ne pas créer de jeton avec des droits d'écriture : le dépôt est public et le build n'a besoin que de lire les sources.
5. Enregistrer les paramètres de source control.
6. Ouvrir **Build Automation > Configurations** et créer une configuration Android.
7. Renseigner :
   - Target name : `WildFrontier-Android`
   - Branch : `dev`
   - Project subfolder path : laisser vide (le projet Unity est à la racine)
   - Unity version : `2022.3.20f1` si cette version est proposée
   - Platform : Android
   - Builder OS : Windows 11 24H2, si proposé pour cette version
   - APK (ne pas sélectionner AAB pour le test direct sur téléphone)
   - Auto-build : désactivé au début, pour éviter de consommer le quota à chaque commit.
8. Enregistrer la configuration, puis lancer un seul build manuel.
9. Quand le build est terminé, consulter les logs. Télécharger l'APK uniquement si le résultat est réussi.

## Si un paramètre n'est pas disponible

Ne pas choisir une version Unity différente au hasard. Faire une capture d'écran de l'écran qui bloque et vérifier les versions d'éditeur et d'agents proposées par Build Automation avant de modifier le projet.

## Sécurité

Ne jamais envoyer le mot de passe Unity, un jeton GitHub ou une clé de signature dans une conversation ou dans un fichier du dépôt. Ne pas activer la signature de publication Google Play pour un simple APK de test.
