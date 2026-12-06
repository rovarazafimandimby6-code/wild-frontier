# WILD FRONTIER — Batch de 50 lots de développement

Branche cible : `dev`  
Périmètre : première zone jouable, forteresse, combat, exploration et stabilité Android.  
Règle : un lot n'est marqué terminé qu'après modification du code et vérification disponible. Une compilation Unity et un test sur appareil restent nécessaires avant validation runtime.

## Défense de la forteresse

1. **Tours de garde automatisées** — quatre tours, acquisition des ennemis visibles, rotation et tirs limités. **CODE AJOUTÉ** ; compilation et test en attente.
2. Réparation et reconstruction des tours avec les ressources de forteresse. **CODE AJOUTÉ** ; validation Unity/Android en attente.
3. Amélioration des tours par niveaux : portée, cadence ou dégâts, sans bonus excessif. **CODE AJOUTÉ** ; validation Unity/Android en attente.
4. Munitions et réserve de composants pour limiter les tirs continus. **CODE AJOUTÉ** : 24 tirs initiaux par tour ; recharge contre 1 ferraille + 1 composant ; validation Unity/Android en attente.
5. Priorité de tir configurable : ennemi proche, brute, tireur ou chef de raid. **CODE AJOUTÉ** : tours avant ciblant les brutes, tours arrière les tireurs ; validation Unity/Android en attente.
6. Indicateurs visuels de dégâts et d'état des tours. **CODE AJOUTÉ** : balise verte/ambre/rouge selon l'intégrité, signal ambre si munitions épuisées ; validation Unity/Android en attente.
7. Postes de garde avec secteurs de surveillance distincts. **CODE AJOUTÉ** : postes nommés et arcs de balayage configurables, orientation propre à chaque garde ; validation Unity/Android en attente.
8. Renforts de gardes déclenchés par l'alarme et les vagues. **CODE AJOUTÉ** : deux réservistes générés au premier déclenchement de l'alarme ; validation Unity/Android en attente.
9. Système de relève des gardes blessés ou perdus. **CODE AJOUTÉ** : garde sous 30 % de santé se replie au refuge et récupère jusqu'à 75 % ; validation Unity/Android en attente.
10. Barricades réparables avec états visuels progressifs. **CODE AJOUTÉ** : renforts métalliques qui changent d'aspect à 75 %, 50 % et 25 % de résistance ; validation Unity/Android en attente.
11. Portes de secours et points de repli pour les résidents. **CODE AJOUTÉ** : deux zones de refuge matérialisées ; résidents et animaux choisissent le refuge le plus proche ; validation Unity/Android en attente.
12. Récompenses de défense équilibrées selon les pertes et les dégâts subis. **CODE AJOUTÉ** : pertes de gardes et structures réduisent le butin ; bonus de composants réservé aux défenses sans perte ; validation Unity/Android en attente.

## Ennemis et tactiques de siège

13. **Groupes d'assaut séparés entre front, flanc ouest et flanc est. CODE AJOUTÉ** : chaque vague répartit ses ennemis sur trois couloirs d'approche avec une légère dispersion ; les raiders conservent leur préférence de flanc.
14. **Rôle de briseur qui cible les structures les plus fragiles. CODE AJOUTÉ** : spécialiste lourd introduit à partir de la vague 5, priorité aux fortifications et dégâts majorés contre les structures.
15. **Tireurs mobiles. CODE AJOUTÉ** : maintien d'une distance de tir, vérification de ligne de vue et déplacement latéral limité si un obstacle bloque le tir ; déplacement direct sans NavMesh.
16. **Chefs de raid avec aura limitée et temps de récupération. CODE AJOUTÉ** : aura de ralliement de 3,5 s, rayon réduit et délai de relance de 5 s.
17. **Éclaireurs qui tentent de détourner les gardes. CODE AJOUTÉ** : les scouts privilégient les gardes proches pour attirer leur attention hors des défenses.
18. **Abandon d'une cible inaccessible. CODE AJOUTÉ** : détection de blocage par faible déplacement sur plusieurs contrôles ; la cible est ignorée temporairement avant repli.
19. **Réduction de la congestion. CODE AJOUTÉ** : séparation latérale légère entre ennemis proches, recalculée à intervalle limité pour contenir le coût CPU.
20. **Retraite des ennemis blessés. CODE AJOUTÉ** : scouts et raiders sous 20 % de santé décrochent et rentrent à leur position d'origine au lieu de reprendre immédiatement l'assaut.
21. **Réaction à l'alarme de forteresse. CODE AJOUTÉ** : le signal de périmètre alerte les ennemis actifs dans un rayon élargi et force une nouvelle sélection de cible.
22. **Renforts depuis plusieurs zones. CODE AJOUTÉ** : les vagues utilisent trois couloirs d'arrivée distincts (ouest, porte frontale, est) avec dispersion limitée.
23. **Composition plafonnée. CODE AJOUTÉ** : maximum de 6 ennemis générés par vague et plafond global configurable de 1 à 16 actifs.
24. **Difficulté progressive. CODE AJOUTÉ** : bonus de santé plafonné à +40 et dégâts plafonnés à +30 % ; les rôles spécialisés apparaissent progressivement.

## Joueur, escouade et PNJ

25. **Ordres d'escouade : suivre, tenir, défendre, attaquer. CODE AJOUTÉ** : commande de maintien sur un point de ralliement, défense locale et attaque autour de ce point ; bouton tactile TENIR ajouté.
26. **Rappel automatique des compagnons éloignés. CODE AJOUTÉ** : au-delà de 20 m, le compagnon abandonne sa cible et rejoint le joueur à vitesse renforcée.
27. **Protection du joueur à terre par le gardien. CODE AJOUTÉ** : le compagnon Guardian interrompt son combat, rejoint le joueur inconscient et tente une assistance.
28. **Réanimation avec délai et récupération limitée. CODE AJOUTÉ** : après 2,4 s au contact, le gardien relève le joueur à 35 % de santé avec protection temporaire ; le respawn temporisé reste le secours si le gardien est absent.
29. **Réactions des civils pendant les alertes. CODE AJOUTÉ** : habitants, marchand et animaux rejoignent le refuge le plus proche et reprennent leurs activités après l'alerte.
30. **Affectation des gardes aux postes. CODE AJOUTÉ** : gardes de la porte principale et des tours affectés à des secteurs fixes ; gardes de cour et du génie conservent leur patrouille.
31. **Dialogue des officiers après les vagues. CODE AJOUTÉ** : dernier numéro de vague repoussé et bilan des pertes affichés dans les dialogues de garnison.
32. **Marchand et ingénieur liés aux ressources. CODE AJOUTÉ** : le marchand affiche le stock actuel ; le chef du génie présente les matériaux disponibles et les consignes de réparation.

## Exploration et monde

33. **Points d'intérêt avec risques et récompenses distincts. CODE AJOUTÉ** : patrouilles spécifiques près des réserves de forêt, du dépôt militaire, de l'aéroport et du point d'eau du désert.
34. **Bases militaires abandonnées. CODE AJOUTÉ** : postes extérieurs, murs brisés, couvertures, routes de patrouille et réserves.
35. **Aéroport abandonné. CODE AJOUTÉ** : hangar en ruine, objets de fouille, caisse scellée et patrouille hostile.
36. **Ruines, maisons et véhicules récupérables. CODE AJOUTÉ** : habitations dégradées, véhicule abandonné et caches de matériaux.
37. **Forêt dense. CODE AJOUTÉ** : ceintures forestières, bosquets, végétation envahissante et artefact dissimulé ; audio d'ambiance dédié encore à enrichir.
38. **Désert. CODE AJOUTÉ** : terrain aride, repères, tablette enfouie et réserve d'eau.
39. **Rivière et cascade. CODE AJOUTÉ** : chenal, berges, bassin, rochers et pont ; la traversée doit encore être vérifiée en jeu.
40. **Routes stratégiques. CODE AJOUTÉ** : réseau de pistes goudronnées, latérite, pierre et chemins endommagés entre les points d'intérêt.
41. **Artefacts persistants. CODE AJOUTÉ** : plusieurs reliques exposées ou cachées, découverte et récompense enregistrées localement.
42. **Décors malagasy. CODE AJOUTÉ** : Rova stylisé, lac Anosy, maisons des Hautes Terres, ravinala, rizières, marché et élevage.

## Survie, progression et qualité

43. **Inventaire de survie à poids limité. CODE AJOUTÉ** : capacité de 24 kg, rations, eau, tissu, herbes et bandages, sauvegardés hors ligne.
44. **Fabrication et soins. CODE AJOUTÉ** : 1 tissu + 2 herbes donnent un bandage ; bouton tactile de fabrication et soin de 35 points.
45. **Sauvegarde locale versionnée. CODE AJOUTÉ** : position sûre, migration des anciennes clés et refus d'enregistrer pendant un respawn.
46. **Difficulté et commandes tactiles. CODE AJOUTÉ** : trois niveaux de dégâts ennemis et sensibilité caméra réglable depuis le HUD.
47. **Profil de performance. CODE AJOUTÉ** : 30 FPS cible, ombres et lumières limitées, anticrénelage désactivé et matériaux de scène partagés par couleur.
48. **Simulation à distance. CODE AJOUTÉ** : mise en veille des ennemis, gardes et civils éloignés ; reprise périodique et maintien du siège actif.
49. **Validation éditeur. CODE AJOUTÉ** : menu de contrôle de la scène, composants du joueur, caméra, EventSystem, scripts manquants et Build Settings ; le build Android échoue si la validation structurale échoue.
50. **Préparation Android. CODE AJOUTÉ** : profil bas de gamme, scène auto-générée avant build cloud, identifiant Android, paysage et ARM64 ; protocole appareil documenté, mesures réelles encore à effectuer.

## État de la livraison

- Les lots précédents de siège et de coordination restent sur la branche `dev`.
- Le nouveau système de tours a été ajouté dans `FortressWatchtowerTurret.cs` et intégré au constructeur de scène.
- Les balises d'état, réservistes de siège, replis des gardes blessés, états visuels des barricades, deux refuges et récompenses pondérées selon les pertes sont codés ; ils restent à compiler et tester dans Unity/Android.
- La sélection de cible des tours utilise une vérification de visibilité afin d'éviter de tirer à travers les murs.
- Les lots 13 à 16 sont codés : trois couloirs d'assaut, briseur spécialisé, repositionnement latéral des tireurs et aura de chef temporisée.
- Les lots 17 à 20 sont codés : éclaireurs attirant les gardes, abandon temporaire des cibles bloquées, espacement anti-empilement et repli des ennemis blessés.
- Les lots 21 à 24 sont codés : réaction à l'alarme, trois zones d'arrivée, plafonds de population et progression de difficulté bornée.
- Les lots 25 à 32 sont codés : commandes d'escouade, rappel des compagnons, réanimation par le gardien, évacuation civile, postes fixes, rapports d'officier et dialogues du marchand/ingénieur.
- Les lots 33 à 42 sont présents dans le générateur de monde ; quatre patrouilles supplémentaires protègent maintenant les caches éloignées.
- Les lots 43 à 50 ont reçu leurs implémentations : inventaire/crafting, options, sauvegarde versionnée, budget de simulation, cache de matériaux, validation bloquante et bootstrap Android (ARM64/paysage).
- La complétion du code ne vaut pas validation de build : aucun APK n'a été produit dans cette session, et la compilation Unity ainsi que le test matériel restent obligatoires.
- Une seconde anomalie de déclaration littérale `\\n` dans `FortressNPCWander.cs` a été corrigée ; les sources de siège et d'évacuation concernées ont été relues.
- Une déclaration dupliquée et mal formée dans le directeur de vagues a été corrigée pendant cette passe ; les fichiers concernés ont été relus sur `dev`.
- **Aucun de ces ajouts n'est déclaré validé en jeu** tant qu'Unity n'a pas compilé la scène et qu'un test Android n'a pas été effectué.


## Perfectionnements complémentaires — passe de finalisation

Les améliorations suivantes ont été ajoutées après la première implémentation des 50 lots :

- Combat : réactions d'impact avec recul, interruption d'une attaque en préparation et esquive temporisée pour les ennemis agiles.
- Lisibilité du combat : télégraphie lumineuse pulsée des frappes lourdes.
- Escouade : les coups des compagnons utilisent les réactions d'impact et génèrent du bruit qui peut attirer les ennemis.
- Inventaire : validation explicite des types d'objets, limite de 999 unités par type et blocage du dépassement de bandages.
- Forteresse : stock plafonné à 99 999 unités, améliorations bornées à 10 niveaux et validation des identifiants.
- Persistance : nettoyage des valeurs invalides de santé des structures et plafonnement des compteurs d'artefacts/XP.
- Validation éditeur : contrôle supplémentaire des composants de déplacement et de combat du joueur, du directeur de vagues et des structures défensives.

Commits de cette passe : `addeb10`, `b3a7df5`, `a16cb3d`, `2e271bb`, `3d4b7f3`, `1ad60ac`, `5d0d01f`, `20ec97b`, `de83112`, `ccefd21`.

**Statut honnête :** modifications enregistrées sur `dev), aucune compilation Unity ni exécution sur appareil n'a été lancée pendant cette passe. Les lots ne sont donc pas déclarés validés en runtime.


## Passe suivante — sauvegarde, escouade et défense automatisée

- Sauvegarde : l'orientation du joueur est désormais prise en compte, même si sa position change peu ; une sauvegarde aérienne n'écrase plus la dernière position sûre.
- Gardien : une réanimation refusée est retentée après un délai, plutôt qu'à chaque frame.
- Tours de garde : les balises d'état sont actualisées périodiquement et les tirs appliquent les réactions d'impact des ennemis.
- Vérification : modifications enregistrées sur `dev`, sans compilation Unity ni test matériel dans cette passe.
- Commits : `e801197`, `afcbef1`, `df5dd06`.


## Prévalidation de la scène Android — 6 décembre 2026

- Le bootstrap Android existant génère la scène jouable avant compilation et l'inscrit dans les Build Settings ; la scène générée n'a donc pas besoin d'être commise manuellement dans Git.
- Le validateur vérifie désormais aussi la présence des trois compagnons, la caméra principale et son lien vers le joueur, l'EventSystem avec son module tactile, le joystick, la zone de regard, les boutons d'attaque et de sprint, ainsi que les HUD de santé, inventaire et options.
- Les contrôles statiques des délimiteurs C# du générateur et du validateur passent. Cela ne remplace pas une compilation Unity, l'exécution de la scène ni un essai sur Android ; ces validations restent à faire avant de déclarer la version finalisée.


## Perfection des contrôles, caméra et combat — 6 décembre 2026

- Le joystick revient à zéro et retrouve sa position initiale si le doigt est interrompu, si l'interface est désactivée ou si l'application perd le focus / passe en pause.
- La zone de regard efface ses deltas en cas d'interruption ; l'adaptateur mobile neutralise déplacement, sprint et entrée caméra lorsqu'il est désactivé ou interrompu.
- La caméra initialise son angle horizontal à partir de l'orientation du joueur restaurée par la sauvegarde locale. En cas d'obstacle, elle se rapproche immédiatement pour éviter de traverser les murs ; le retour à sa distance normale reste amorti.
- Les attaques de mêlée du joueur vérifient désormais la ligne de vue avant d'infliger des dégâts, comme le font déjà les compagnons.
- Le composant de santé rejette les valeurs non finies pour les dégâts, les soins et la santé maximale, afin d'éviter les états NaN / Infinity.
- Les six scripts C# modifiés ont passé un contrôle statique d'équilibrage des délimiteurs. Aucune compilation Unity ni validation sur appareil n'a encore été effectuée.


## Endurance et sprint tactique — 6 décembre 2026

- Le sprint consomme désormais une réserve d'endurance ; à zéro, le joueur revient à la marche jusqu'à récupération partielle.
- L'endurance remonte après un court délai sans sprint, ce qui évite le sprint permanent et donne une vraie valeur au déplacement prudent.
- Le HUD mobile affiche une jauge compacte sous la barre de santé, avec une couleur qui évolue selon la réserve.
- Les bruits de course ne sont émis que lorsque le sprint est réellement actif : une demande de sprint sans endurance ne déclenche pas de bruit de sprint.
- Modifications enregistrées sur `dev`. Vérification statique uniquement ; compilation Unity et essai sur appareil non effectués.


## Interface d'accueil et blessures — 6 décembre 2026

- Ajout d'un véritable écran d'accueil plein écran en français, avec identité du jeu, briefing de terrain, bouton Commencer, accès aux options et rappel du mode solo hors ligne.
- L'accueil met la simulation en pause ; le bouton MENU ouvre le même panneau pendant la partie et permet de reprendre sans recharger la scène.
- Les options d'accueil permettent de modifier la difficulté et la sensibilité de caméra ; les valeurs restent gérées par le système de préférences existant.
- Le HUD de jeu est maintenant séparé du menu afin que l'accueil et la pause puissent l'afficher/masquer sans désactiver les systèmes de jeu.
- Blessures tactiques : sous 55 % de santé, la vitesse est légèrement réduite ; sous 25 %, la pénalité devient plus marquée. Les soins restaurent progressivement la mobilité en même temps que la santé.
- La barre de santé change de couleur selon l'état du joueur.
- Modifications enregistrées sur `dev`. Contrôle statique uniquement ; pas de compilation Unity ni de test appareil.


### Fiabilisation de l'interface générée

- Les références des panneaux et contrôles créés par le constructeur de scène sont sérialisées pour rester disponibles après chargement de la scène.
- Le jeu est mis en pause au démarrage réel de la scène, et non pendant la génération dans l'éditeur.
- Les actions des boutons d'accueil, de pause et de soins sont reliées au démarrage du jeu, après chargement des objets UI.
- Les commandes de difficulté/sensibilité redondantes ont été retirées du HUD de combat : elles restent accessibles depuis l'accueil et le menu pause.
- Le validateur vérifie désormais la hiérarchie Gameplay HUD, l'écran d'accueil, la jauge d'endurance et le contrôleur de blessures.


## Interface vivante et ordres d'escouade — 6 décembre 2026

- L'accueil affiche maintenant le nombre d'ennemis actifs dans le rapport de terrain, actualisé une fois par seconde.
- Les transitions du menu utilisent le temps non mis à l'échelle : le fondu reste fluide même lorsque le jeu est en pause.
- La touche Retour/Echap Android ferme d'abord les options, reprend la partie depuis le menu ou ouvre la pause pendant le jeu.
- Le passage de l'application en arrière-plan ouvre automatiquement la pause afin d'éviter de laisser le personnage vulnérable.
- Les quatre ordres d'escouade ont un état visuel actif ; le bouton sélectionné est mis en évidence via un événement, sans boucle de vérification permanente.
- Vérification statique prévue après enregistrement ; compilation Unity et test sur appareil non effectués.


### Retour visuel des dégâts et vérification UI

- Ajout d'un flash rouge bref lorsqu'un coup réduit la santé du joueur.
- Si la santé reste critique, une pulsation rouge discrète persiste jusqu'à ce que le joueur récupère ; elle disparaît au-dessus du seuil critique.
- Le voile de dégâts ne capte pas les touchers et ne bloque donc pas les commandes tactiles.
- Le validateur de scène exige désormais ce composant sur le Canvas.


## Commandement lisible de l'escouade — 6 décembre 2026

- Ajout d'un indicateur compact dans le HUD : SUIVRE, POSITION TENUE, DÉFENSE DU SECTEUR ou ASSAUT.
- L'indicateur suit directement l'événement de changement d'ordre ; aucun polling permanent ni recherche d'objet à chaque frame.
- Le validateur de scène exige le composant d'état d'escouade sur la racine du HUD.
- Contrôle statique et intégration au générateur uniquement ; compilation Unity et test tactile Android encore requis.


## Netteté et rendu mobile — 6 décembre 2026

- Ajout d'un profil de rendu mobile : anticrénelage MSAA 4x, filtrage anisotrope, textures en pleine résolution, LOD légèrement renforcé et ombres stables à distance maîtrisée.
- La caméra désactive le HDR coûteux sur les appareils modestes et active le MSAA / l'occlusion culling.
- Les matériaux générés utilisent une finition de surface moins mate, sans filtre de grain ni effet pixelisé ajouté.
- Le brouillard est réduit pour conserver davantage de détails dans les zones lointaines.
- Cette passe améliore la netteté et la présentation du rendu existant ; elle ne remplace pas encore les modèles 3D détaillés, textures haute définition et animations capturées qui restent nécessaires pour un rendu réellement moderne.
- Modifications enregistrées sur dev. Aucun lancement Unity, compilation ou test sur téléphone effectué.


## Détails 3D et surface naturelle — 6 décembre 2026

- Le terrain reçoit une texture de sol procédurale 512×512, douce et multiscalaire, avec filtrage trilinéaire et anisotropie ; elle évite l'aspect monochrome sans ajouter de bruit numérique ni de grain de film.
- Les personnages ont des proportions de tête légèrement affinées, des oreilles, une bouche, un col, une boucle de harnais et des semelles distinctes pour enrichir leur silhouette à la caméra troisième personne.
- Ces éléments restent générés dans Unity avec des primitives : c'est une amélioration de la maquette 3D, pas encore un remplacement par des modèles humains scannés ou sculptés, ni par des textures PBR photographiques.
- Modification enregistrée sur dev. Contrôle statique seulement ; génération de la scène, compilation et rendu Android non testés.

## Silhouettes de végétation et robustesse des matériaux — 6 décembre 2026

- Les arbres utilisent désormais une couronne composée de plusieurs volumes de feuillage, avec deux branches inclinées au lieu d'une seule sphère posée sur un tronc.
- Les buissons ont des orientations légèrement variées et plusieurs teintes végétales pour casser la répétition visuelle.
- Les colliders décoratifs du feuillage, des branches et des buissons sont supprimés : ils ne bloquent plus les déplacements ni les interactions.
- Les troncs et rochers gardent leur collision physique.
- Le générateur de matériaux signale explicitement l'absence de shader compatible au lieu de tenter de créer un matériau invalide.
- Les objets restent des meshes/primitives procéduraux Unity ; cette passe améliore les silhouettes et la lisibilité, mais ne constitue pas encore une végétation photoréaliste.
- Contrôle statique du code uniquement ; pas de compilation Unity, génération de scène ni test de performances sur le ZTE.

## Passe 3D globale : reliefs, rochers et armures — 6 décembre 2026

- Les montagnes de l'horizon ne sont plus des blocs rectangulaires : chaque crête possède un profil irrégulier à plusieurs sommets et un volume extrudé.
- Les rochers de la forêt utilisent des meshes procéduraux irréguliers à plusieurs anneaux, avec collision physique conservée.
- Les meshes de relief et de rochers sont enregistrés comme assets Unity réutilisables dans `Assets/WildFrontier/Scenes/Generated` afin de rester référencés après la sauvegarde/reconstruction de la scène.
- Les protections de torse du joueur et des Brutes adoptent une forme arrondie plutôt qu'une plaque cubique plate.
- La génération des reliefs reste déterministe : mêmes graines, mêmes formes à chaque reconstruction.
- Cette amélioration réduit les silhouettes cubiques, mais les personnages et décors restent des modèles procéduraux stylisés, pas encore des assets scannés ou des textures PBR photographiques.
- Vérification du code et des références uniquement ; pas de compilation Unity, génération de scène ou test sur appareil.
