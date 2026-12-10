# Android cloud build (sans ordinateur pour lancer le build)

Le dépôt peut lancer une compilation Unity sur GitHub Actions. Cela ne signifie pas que l'APK est déjà prêt : Unity doit être autorisé à compiler avec une licence Unity Personal valide.

## 1. Créer la licence Unity Personal

La méthode recommandée pour une licence Personal est Unity Hub sur un ordinateur :

1. Ouvrir https://id.unity.com/ et se connecter au compte Unity.
2. Installer et ouvrir Unity Hub sur un ordinateur, puis se connecter avec ce même compte.
3. Dans Unity Hub, ouvrir **Preferences/Settings > Licenses**.
4. Appuyer sur **Add** puis choisir **Get a free Personal license** et terminer l'activation.
5. Récupérer le fichier de licence Personal `.ulf` créé par Unity Hub. Ne pas publier ce fichier.

Important : Unity ne prend plus en charge l'ancienne activation manuelle `.alf` pour les licences Personal. Ne pas suivre un ancien tutoriel GameCI qui demande de téléverser un `.alf` sur le portail manuel Unity.

## 2. Ajouter les secrets GitHub

Dans le dépôt `rovarazafimandimby6-code/wild-frontier` :

1. Ouvrir **Settings > Secrets and variables > Actions**.
2. Appuyer sur **New repository secret**.
3. Créer les trois secrets suivants :

| Nom exact | Valeur |
|---|---|
| `UNITY_LICENSE` | Tout le contenu du fichier de licence `.ulf` |
| `UNITY_EMAIL` | L'adresse e-mail du compte Unity |
| `UNITY_PASSWORD` | Le mot de passe du compte Unity |

Ne jamais coller ces valeurs dans une issue, un commit, un fichier du dépôt ou une conversation. Les saisir uniquement dans les champs GitHub Secrets. Ne communique jamais ton mot de passe Unity à une autre personne.

## 3. Lancer la compilation depuis Android

1. Ouvrir https://github.com/rovarazafimandimby6-code/wild-frontier/actions
2. Sélectionner **WILD FRONTIER - Android APK**.
3. Appuyer sur **Run workflow**, choisir la branche `dev`, puis confirmer.
4. Ouvrir le nouveau run et consulter les étapes en cas d'échec.
5. Si le run réussit, ouvrir **Artifacts** et télécharger `WILD-FRONTIER-Android-APK`.

## 4. Ce que le premier APK signifie

- Le workflow utilise Unity 2022.3.20f1 et cible Android.
- Le callback éditeur `AndroidBuildBootstrap` génère et inscrit `Prototype_Area.unity` avant le build Android ; il ne peut pas corriger une erreur C# empêchant la compilation.
- Le premier APK est un build de validation, pas la V1 complète.
- Il faudra ensuite installer l'APK sur un appareil Android, vérifier le démarrage, les commandes, les performances, la sauvegarde et les erreurs.
- Le protocole de test est décrit dans `docs/ANDROID_VALIDATION_PROFILE.md`.

Le dépôt doit rester public pour utiliser les minutes GitHub Actions gratuites selon les quotas et conditions applicables à GitHub.
