# WILD FRONTIER — audit maître de finalisation

Date de l'audit : 10 décembre 2026  
Branche examinée : `dev`  
Cible : Unity 2022.3.20f1, Android, appareils d'entrée de gamme (4 Go RAM)

> **Statut général : prototype riche en systèmes, mais non certifié comme jeu final.** La présence d'un script ou d'un composant dans le dépôt ne prouve ni sa compilation, ni son branchement correct dans la scène, ni son fonctionnement en jeu. Les points ci-dessous doivent être validés dans Unity et sur appareil.

## 1. Règles de clôture

Un point ne peut passer à « terminé » que si les quatre conditions suivantes sont réunies :

1. Le code et les ressources nécessaires sont présents dans la branche.
2. La scène de test est générée sans erreur et le validateur Unity passe.
3. Le comportement est testé en jeu, y compris les cas limites et les sauvegardes.
4. Le résultat est vérifié sur Android réel avec mesures de stabilité et de performances.

Les contrôles statiques du dépôt ne remplacent pas les étapes 2 à 4.

## 2. Audit par domaine

| Domaine | Éléments repérés dans le dépôt | Statut de clôture |
|---|---|---|
| Déplacement et caméra troisième personne | contrôleur joueur, caméra, esquive, sprint et commandes tactiles | Implémentation présente ; collisions, fluidité et animations à tester |
| Combat du joueur | contrôleur de combat, dégâts, santé et feedback HUD | Implémentation présente ; équilibrage et tests en jeu requis |
| Créatures mythologiques | identités, mouvements procéduraux, IA et archétypes | Implémentation présente ; diversité, détection, navigation et combat à valider |
| Créatures colossales | attaques, points faibles, HUD, récompenses et impact sur le siège | Implémentation présente ; échelle, hitboxes, animations et performances à valider |
| Survie | faim, soif, fatigue, exposition, blessures, vêtements et soins | Implémentation présente ; boucle complète et sauvegarde à tester |
| Mort et réapparition | santé, inconscience/réapparition et point sûr de la forteresse | Implémentation présente ; pertes, récupération et exploitabilité à tester |
| Inventaire et artisanat | inventaire pondéré, collecte, tente, feu, cuisine, purification et ateliers | Implémentation présente ; transactions, capacité et interface à tester |
| Expéditions et réserves | caches, objectifs, butin et dépôt de retour | Prototype local présent ; boucle complète à tester |
| Forteresse | portes, défenses, gardes, soins, puits, ateliers et vagues de siège | Construction générée par éditeur ; navigation, interactions et siège à tester |
| Monde malgache | reliefs, lieux, routes, régions éloignées et points d'intérêt | Prototype de scène ; cohérence géographique, densité et limites de carte à inspecter |
| Météo et cycle jour/nuit | pluie, orage, éclairs, tonnerre, vent, oiseaux et profils régionaux | Implémentation présente ; rendu, audio et coût GPU/CPU à mesurer |
| Sauvegarde hors ligne | gestionnaire de sauvegarde locale | Implémentation présente ; fermeture forcée, reprise et corruption à tester |
| Interface et menus | écran d'accueil, HUD, carte, inventaire et panneaux de survie | Implémentation présente ; ergonomie tactile, lisibilité et absence de chevauchement à tester |
| Optimisation Android | garde de performance et qualité visuelle mobile | Paramètres présents ; aucun FPS, mémoire ou test thermique certifié |
| Multijoueur | ponts réseau, session, avatars et états réseau | Squelettes et composants présents ; architecture serveur autoritaire, sécurité, persistance et tests multi-clients non certifiés |
| Livraison Android | workflow de build et bootstrap éditeur | Configuration présente ; build Unity/APK non vérifié |

## 3. Bloquants avant une version hors ligne installable

- Générer la scène avec **Wild Frontier → Build First Playable Test Scene**.
- Exécuter **Wild Frontier → Validate Prototype Scene** et corriger chaque erreur, avertissement critique et script manquant.
- Vérifier les références, tags, couches, colliders, rigidbodies, points d'apparition et chemins de navigation.
- Jouer une session complète : démarrage, collecte, faim/soif, fabrication, exploration, combat, blessure, mort, réapparition, dépôt, sauvegarde, fermeture et reprise.
- Vérifier que les créatures et les vagues de siège n'apparaissent pas dans des lieux bloqués ou hors limites.
- Tester les contrôles tactiles en paysage sur un téléphone Android 4 Go.
- Mesurer FPS, mémoire, temps de chargement, chauffe, consommation batterie et stabilité sur une session prolongée.
- Produire un APK signé/installable, l'installer sur appareil et vérifier le lancement sans Unity Editor.

## 4. Conditions avant d'ouvrir le multijoueur

Le multijoueur ne doit pas être déclaré terminé parce que des composants réseau existent. Il faut au minimum :

- autorité serveur pour santé, dégâts, inventaire, butin, progression, économie et interactions ;
- validation serveur de chaque action et protection contre les duplications/triches ;
- authentification, création de session, reconnexion et gestion des déconnexions ;
- synchronisation des joueurs, créatures, objets, portes, défenses et événements de monde ;
- persistance serveur indépendante de PlayerPrefs ;
- tests avec plusieurs clients réels, latence, perte réseau et reconnexion ;
- contrôle de charge et limites de population adaptées au serveur choisi.

La progression locale ne doit pas devenir la source de vérité d'une session en ligne.

## 5. Ordre de finalisation obligatoire

1. **Compilation et scène** — corriger les erreurs Unity et fiabiliser le générateur/validateur.
2. **Boucle hors ligne** — rendre chaque action de survie, combat, exploration, blessure et mort cohérente de bout en bout.
3. **Monde et forteresse** — vérifier les limites, collisions, navigation, zones, interactions et siège.
4. **Interface** — contrôler chaque écran sur format paysage mobile, sans débordement ni commandes inaccessibles.
5. **Sauvegarde** — valider sauvegarde/reprise et cas de fermeture anormale.
6. **Performance Android** — profiler sur le téléphone cible et réduire les coûts jusqu'à obtenir une stabilité acceptable.
7. **APK** — construire, installer et tester le paquet réellement livré.
8. **Multijoueur** — seulement après validation hors ligne, terminer le serveur autoritaire et les tests multi-clients.

## 6. Rapport de validation à renseigner

| Vérification | Résultat |
|---|---|
| Compilation Unity 2022.3.20f1 | Non exécutée dans cet audit |
| Génération de scène | Non exécutée dans cet audit |
| Validateur de scène | Non exécuté dans cet audit |
| Tests de gameplay dans Unity | Non exécutés dans cet audit |
| Tests Android sur appareil | Non exécutés dans cet audit |
| Mesures FPS / mémoire / chauffe | Non disponibles |
| APK installé et lancé | Non vérifié |
| Multijoueur multi-clients | Non certifié |

## 7. Définition de « terminé »

WILD FRONTIER sera considéré comme finalisé pour sa première version hors ligne uniquement lorsque toutes les vérifications des sections 3 et 6 seront passées et qu'un APK aura été installé et testé sur l'appareil cible. Le multijoueur restera un jalon distinct, à clôturer après mise en place et validation de l'autorité serveur.

Aucun système ne doit être qualifié de « validé » sur la seule base de son existence dans le dépôt.
