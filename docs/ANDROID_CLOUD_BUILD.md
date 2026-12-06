# Android cloud build (sans ordinateur)

Le dépôt peut lancer une compilation Unity sur GitHub Actions. Cela ne signifie pas que l'APK est déjà prêt : Unity doit être autorisé à compiler avec une licence Unity Personal valide.

## Pré-requis unique

1. Créer/ouvrir un compte Unity et accepter la licence Unity Personal : https://id.unity.com/
2. Obtenir le contenu de licence Unity au format attendu par GameCI (fichier de licence Unity en XML).
3. Dans GitHub, ouvrir Settings > Secrets and variables > Actions > New repository secret.
4. Nommer le secret exactement `UNITY_LICENSE` et coller le contenu XML de la licence. Ne jamais publier ce contenu dans un fichier du dépôt, un commit ou un message public.

La génération du fichier de licence peut nécessiter une activation Unity sur un ordinateur. Si c'est le cas, il faudra emprunter temporairement un ordinateur ou utiliser une méthode d'activation cloud officiellement prise en charge par Unity/GameCI ; ne pas acheter une licence ni fournir de mot de passe à un tiers.

## Lancer depuis Android

1. Ouvrir l'onglet Actions du dépôt : https://github.com/rovarazafimandimby6-code/wild-frontier/actions
2. Choisir « WILD FRONTIER - Android APK ».
3. Appuyer sur « Run workflow » sur la branche `dev`.
4. Attendre la fin du job.
5. Ouvrir le run réussi, descendre à Artifacts et télécharger `WILD-FRONTIER-Android-APK`.

## Limites connues

- Le workflow utilise Unity 2022.3.20f1 et construit un APK Android.
- Le callback éditeur `AndroidBuildBootstrap` génère et inscrit `Prototype_Area.unity` avant le build Android ; il ne peut pas corriger une erreur C# empêchant la compilation des scripts.
- Les scripts doivent d'abord passer une compilation réelle. Après le build, exécuter aussi `Wild Frontier → Validate First Playable Scene` dans Unity pour contrôler les références et la configuration.
- Le premier APK est un build de validation, pas la V1 complète.
- Le profil et le protocole de test appareil sont décrits dans `docs/ANDROID_VALIDATION_PROFILE.md`.
- Le dépôt doit rester public pour que les minutes GitHub Actions gratuites puissent être utilisées selon les quotas applicables ; les quotas et conditions GitHub peuvent changer.
