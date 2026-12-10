# WILD FRONTIER — périmètre multijoueur cible

## Cible produit

Jeu 3D multijoueur open world RPG / RP dans un univers fictif inspiré de Madagascar. Le monde partagé, les interactions entre joueurs et la persistance serveur sont le cœur de l'expérience. Il n'y a pas de campagne solo obligatoire, pas de progression par chapitres et pas de scénario linéaire imposé.

## Boucle de jeu

Les joueurs rejoignent un monde partagé, explorent, développent leur personnage, choisissent librement leurs activités, rencontrent d'autres joueurs, coopèrent ou entrent en compétition, puis retrouvent leur progression lors de leur prochaine connexion.

## Systèmes prioritaires

- Identité joueur, authentification, création de session et reconnexion.
- Serveur autoritaire pour les positions, états critiques, interactions et résultats.
- Synchronisation fluide des joueurs, animations, montures, véhicules et objets.
- Persistance serveur : personnage, inventaire, monnaie, propriétés, réputation et état des activités.
- Monde partagé : zones, météo, cycle jour/nuit, ressources, créatures, PNJ et événements.
- Activités libres : métiers, collecte, artisanat, commerce, exploration, défense, courses et activités coopératives.
- Expéditions des bataillons d'exploitation : fouille de dépôts et de lieux éloignés, récupération de vivres, eau, médicaments, matériaux, pièces mécaniques, données de recherche, semences et artefacts, avec transport du butin vers les réserves des bases.
- Groupes, invitations, chat, échanges sécurisés et gestion des conflits.
- Outils de modération, validation des actions côté serveur et protection contre la triche.
- Optimisation Android, reconnexion après coupure et gestion des joueurs absents.

## Éléments retirés du périmètre

- Chapitres narratifs numérotés et campagne solo obligatoire.
- Objectifs principaux qui imposent le même parcours à tous.
- Décisions narratives locales qui déterminent l'histoire globale du monde.
- Sauvegarde locale comme source de vérité pour les données multijoueurs.
- Longues cinématiques qui immobilisent ou interrompent les autres joueurs.

Les quêtes facultatives, mystères, histoires de factions, événements d'horreur et missions coopératives restent possibles uniquement comme contenus libres, rejouables ou dynamiques, gérés par le serveur et sans bloquer la progression des autres joueurs.

## Ordre de réalisation — survie avant réseau

1. Stabiliser déplacement, caméra, collisions et animations.
2. Construire une boucle de survie complète : faim, soif, fatigue, blessures, ressources et soins.
3. Ajouter abris réellement utiles, feu de camp, repos, cuisine, eau potable et météo/exposition.
4. Créer des menaces crédibles : détection, poursuite, perte de vue, embuscade, fuite et récupération après danger.
5. Équilibrer les phases de tension et les moments de répit dans des refuges temporaires qui ne garantissent jamais une sécurité absolue.
6. Tester la boucle sur Android et corriger les abus, blocages et incohérences.
7. Seulement après validation de la survie solo, concevoir le serveur autoritaire et convertir les systèmes en états synchronisés.

## État de la survie — implémentation locale à valider

La branche contient maintenant les briques locales suivantes :

- Faim et soif qui diminuent avec le temps, consommation de rations, conserves, viande séchée, fruits et repas cuisinés.
- Actions tactiles pour manger et boire, avec sélection d'un aliment disponible et rafraîchissement du HUD après collecte.
- Inventaire pondéré, limites de quantité, amélioration du sac, fabrication de bandages et soins.
- Fatigue, pénalité de déplacement aux seuils élevés et fatigue accrue pendant le sprint.
- Tente transportable et zone de repos ; foyer portable avec combustible, cuisson et purification de l'eau.
- Exposition à la pluie, séchage sous abri et dégâts lorsque l'exposition devient dangereuse avec du vent.
- Recettes de vêtements et logique d'équipement pour veste, imperméable et bottes ; les bottes réduisent la fatigue de déplacement.
- Actions tactiles de terrain pour poser/plier la tente, poser/allumer/récupérer le foyer, cuisiner la viande ou le poisson cru et purifier l'eau lorsque les conditions sont réunies.
- Actions tactiles de vêtements : fabriquer une veste, un imperméable ou des bottes avec les matériaux requis, les équiper et les retirer. L'effet de protection contre la pluie et de fatigue des bottes est appliqué par les contrôleurs locaux.

**Limites actuelles :** ces systèmes utilisent encore PlayerPrefs localement et ne sont pas autoritaires côté serveur. Les vêtements n'ont pas encore de modèles visuels équipés sur le personnage. Les actions de fabrication/équipement ne disposent pas encore d'une interface complète. Les visuels générés du foyer, de la tente et de l'abri restent des primitives de prototype. Les valeurs d'équilibrage, collisions, déclencheurs et interactions doivent être testés dans Unity et sur Android.

## Services de la citadelle — puits d'eau

- Le puits protégé de la citadelle est désormais un point d'interaction tactile : à proximité, le joueur peut récupérer une unité d'eau brute.
- La réserve est limitée à trois prélèvements par jour UTC et est sauvegardée localement ; l'eau brute doit ensuite être bouillie sur un feu allumé avant consommation.
- Le prélèvement respecte la capacité pondérale de l'inventaire et n'enregistre pas de prélèvement si le sac est plein.
- L'action est bloquée pendant une session réseau tant que les réserves et l'inventaire ne sont pas autoritaires côté serveur.

**Limites :** cette réserve quotidienne est une règle de prototype local, pas un stock collectif partagé. Le puits, son interaction et son renouvellement doivent être testés dans Unity et sur Android.

## Atelier de la citadelle — artisanat local

- Cinq établis tactiles sont installés devant l'atelier : bandages, veste chaude, imperméable, bottes de randonnée et amélioration du sac.
- Chaque établi appelle les recettes déjà définies dans l'inventaire ; les coûts en tissu, herbes et cuir, le poids maximal et les quantités sont donc contrôlés par les mêmes transactions que l'artisanat de terrain.
- Les recettes échouent sans consommer de matériaux si les ressources ou la capacité du sac sont insuffisantes.
- Les interactions d'artisanat sont bloquées pendant une session réseau tant que l'inventaire et les recettes ne sont pas validés côté serveur.

**Limites :** les établis sont des stations de prototype locales, sans animation d'artisanat, sans stock partagé et sans synchronisation multijoueur. Leur placement, leur accessibilité et les recettes doivent être testés dans Unity et sur Android.

## Expéditions — prototype local ajouté

- Quatre caches de fouille sont placés dans des lieux éloignés : station de recherche forestière, hangar de l'aéroport, chambre profonde de la grotte et réserve du hameau.
- Chaque cache possède une table de butin dédiée : ressources de survie, nourriture, médicaments, matériaux, pièces mécaniques, semences, données et artefacts.
- Le contenu est généré lors de la première fouille puis conservé localement par identifiant de site. Un joueur peut revenir après avoir libéré de la place dans son sac pour récupérer le butin restant.
- La fouille est disponible avec la touche E et un bouton tactile contextuel qui apparaît à proximité d'une cache. Les quantités sont soumises au poids et à la capacité de l'inventaire.
- Un bouton compact « EXPÉDITIONS » ouvre le panneau des six objectifs et affiche leur progression locale ; le bouton de fouille affiche le nom de la cache proche.
- Les déclencheurs de cache suivent les différents colliders du personnage afin qu'une sortie d'un collider secondaire ne coupe pas prématurément l'interaction.
- Un dépôt de retour est installé dans la forteresse : un bouton tactile contextuel permet d'y déposer les ressources d'expédition transportées (nourriture, médicaments, pièces, artefacts, données, semences et matériaux utiles).
- Les stocks déposés et les points de contribution du joueur sont conservés localement. Les objectifs de récupération restent distincts du dépôt : fouiller fait progresser l'objectif, rentrer permet de sécuriser les objets dans la réserve.
- Un suivi local de six objectifs de récupération est attaché au joueur : conserves, médicaments, pièces mécaniques, artefacts, données de recherche et semences. Les quantités récupérées depuis les caches font progresser les objectifs et leur état est sauvegardé.
- De nouveaux types d'objets ont été ajoutés à l'inventaire : artefact ancien, données de recherche, pièces mécaniques, semences et médicaments. Les retours d'inventaire affichent maintenant les bons noms pour ces objets.

**Limites :** ce système est encore local à un appareil et ne représente pas encore une expédition de bataillon synchronisée entre joueurs. Il n'y a pas encore de gestion d'équipe, de trajet planifié, de dépôt collectif ni d'interface tactile de fouille ou d'affichage visuel des objectifs. Ces éléments devront être reliés au serveur autoritaire avant le multijoueur. La génération de scène, les collisions et l'interaction doivent être testées dans Unity et sur Android.

## Clôture de la version hors-ligne avant le multijoueur

La version hors-ligne est le jalon prioritaire. Elle doit être jouable sans compte ni connexion réseau et conserver localement la progression du personnage. Le périmètre de validation avant toute intégration réseau est :

- Démarrage direct de la scène jouable et commandes tactiles Android.
- Déplacement, caméra, collisions, combat, dégâts, mort et réapparition.
- Faim, soif, fatigue, blessures, soins, abris, feu, cuisine, eau potable et vêtements.
- Inventaire, collecte, artisanat, expéditions, dépôts, progression RPG et activités du monde.
- Sauvegarde/reprise après fermeture et mise en arrière-plan, y compris dans les secteurs éloignés.
- Vérification de la carte complète, des limites physiques, des interactions et des performances sur appareil Android.

**Corrections enregistrées :** la sauvegarde de position acceptait auparavant seulement les coordonnées à ±200 m alors que le terrain généré mesure 600 × 600 m. La limite de position sûre est maintenant portée à ±298 m, à l'intérieur des murs de bordure placés à ±301 m. La santé du joueur est également sauvegardée localement à intervalles courts et lors de la mise en arrière-plan/fermeture, puis restaurée au démarrage. Une valeur de santé nulle n'écrase pas la dernière sauvegarde vivante, afin de laisser fonctionner la réapparition. Ces changements de sauvegarde doivent encore être vérifiés dans Unity et sur Android.

Le multijoueur ne commence qu'après validation de cette liste. Les données locales devront ensuite être migrées vers un modèle de sauvegarde serveur autoritaire, sans rendre la connexion obligatoire pour le mode hors-ligne.

## Commandes mobiles — confort de jeu

- Le sprint peut maintenant se déclencher automatiquement lorsque le joystick est poussé presque à fond ; une pression sur le bouton SPRINT reste possible. Le déplacement partiel du joystick conserve la marche, et la consommation d'endurance continue de limiter la course.
- Un bouton tactile ESQUIVE est ajouté au HUD. Il appelle le contrôleur d'esquive existant : direction basée sur le joystick et la caméra, coût d'endurance, délai de récupération et très courte fenêtre d'invulnérabilité déjà définis par le contrôleur.
- Le bouton est placé près des actions de combat, sans remplacer l'attaque ni le sprint.
- Ces améliorations rendent les actions essentielles accessibles en un geste, sans automatiser le combat ni supprimer le risque de survie.

**Validation restante :** la scène doit être régénérée avec « Wild Frontier / Build First Playable Test Scene », puis contrôlée avec le validateur Unity et testée sur Android. Le dépôt contient le code et la génération du bouton, mais aucune compilation Unity ni APK n'a été exécutée ici.

## Interface d'accueil et confort mobile

- L'accueil est réorganisé en paysage sur deux zones : actions principales à gauche, briefing de mission court à droite. Le monde 3D reste visible derrière un voile sombre moins opaque.
- Les actions sont hiérarchisées : jouer en solo, options et partie en ligne. Le briefing rappelle quatre objectifs de survie sans imposer une longue page à faire défiler.
- Les panneaux Options et Partie en ligne gardent leurs fonctions existantes. Le bouton de pause en jeu devient un contrôle compact.
- Les quatre ordres d'escouade sont plus compacts afin de libérer l'écran. Les libellés des commandes tactiles sont harmonisés et l'action d'attaque est en français.
- L'attaque de mêlée est plus tolérante sur écran tactile : portée et zone de contact légèrement augmentées, angle d'accroche élargi. La ligne de vue, le délai entre attaques, les dégâts et les limites réseau restent actifs.

**Validation restante :** vérifier les proportions sur plusieurs formats Android, l'ouverture/fermeture des panneaux, le bouton de pause, les interactions en ligne et le comportement réel de l'assistance au combat dans Unity. Aucun test APK n'a été exécuté pour ce lot.

## État réel actuel

La branche `dev` contient un prototype Unity essentiellement local/hors ligne. Plusieurs systèmes de survie, d'exploration, de progression et de sauvegarde locale sont présents dans le code, mais leur intégration complète, leur équilibre et leur fonctionnement en jeu restent à tester. Le multijoueur, le serveur persistant et la synchronisation sont des objectifs ultérieurs, pas des fonctionnalités validées. Aucun APK final hors-ligne ou multijoueur n'est confirmé à ce stade.

## HUD de survie — lisibilité mobile

- Le résumé d'inventaire est déplacé vers le coin supérieur droit et réduit pour limiter son emprise sur la vue du terrain.
- Les actions FABRIQUER, SOIGNER et BLESSURE utilisent des boutons tactiles plus courts, des libellés simplifiés et des couleurs distinctes selon l'action.
- Les états pressé/survolé ont un retour visuel rapide ; la navigation clavier/sélection automatique est désactivée pour éviter un focus parasite sur mobile.
- Les conditions d'affichage restent liées aux ressources, aux bandages et à la présence d'une contusion : aucune action indisponible n'est affichée.

**Validation restante :** contrôler les chevauchements avec la mini-carte, les commandes tactiles et les bords d'écran sur plusieurs résolutions Android. Aucun test Unity ou APK n'a été exécuté pour ce lot.

## Réorganisation du HUD — hiérarchie des besoins

- Les indicateurs FAIM/SOIF occupent maintenant une ligne dédiée en haut à droite, avec les actions MANGER et BOIRE juste en dessous.
- Le résumé du sac et les actions de soin/fabrication sont déplacés plus bas dans la même colonne, afin de ne plus se superposer aux indicateurs de besoins.
- Les boutons MANGER/BOIRE sont plus compacts et différenciés visuellement ; les actions restent masquées si les ressources nécessaires manquent.
- Cette réorganisation vise les écrans paysage tactiles et conserve les commandes de déplacement, de caméra et de combat sur leurs zones dédiées.

**Validation restante :** vérifier les ancrages, marges de sécurité et chevauchements sur les résolutions 16:9 et les formats paysage plus étroits dans Unity/Android. Aucun rendu ni APK n'a été testé pour ce lot.

## Interface de combat contre les créatures colossales

- Chaque créature équipée de `ColossalCreatureCombat` reçoit automatiquement un HUD de boss compact, sans configuration manuelle dans la scène.
- La jauge de santé et la phase ne s'affichent que lorsque le joueur est à moins de 95 mètres ; elles disparaissent lorsque le joueur s'éloigne ou que la créature est vaincue.
- Le bandeau signale les fenêtres tactiques : créature déséquilibrée, noyau exposé ou phase active. Il écoute les événements de combat au lieu de recalculer la santé à chaque image.
- Le HUD utilise le Canvas existant et une présentation paysage en haut de l'écran ; il ne remplace pas les commandes tactiles.

**Validation restante :** vérifier dans Unity que les créatures colossales possèdent bien un Canvas actif, que la jauge suit les dégâts répliqués en réseau et que le bandeau ne chevauche pas les autres éléments sur les petits écrans. Aucun test de compilation Unity ni APK n'a été exécuté pour ce lot.

## Bestiaire hybride — mythes malagasy et folklore étranger

La scène prototype ajoute sept archétypes distincts, avec identité de bestiaire, origine, note de terrain, niveau de menace et conseil tactique :

- **Légendes malagasy :** Bibiolona (silhouette équine et humanoïde, charge), Kelibetratra (petit ogre mobile), Rapeto (géant lourd), Kalanoro (petit prédateur furtif).
- **Folklore étranger :** Loup-garou (poursuite rapide), Spectre des bois (approche inquiétante), Gargouille éveillée (sentinelle lourde avec ailes de pierre).

Les identités sont centralisées dans `MythicCreatureIdentity` pour permettre un futur codex, des fiches d'observation et des récompenses propres à chaque espèce. Les modèles utilisent actuellement des formes 3D procédurales et des statistiques de combat différenciées ; ils ne disposent pas encore de squelettes, animations ou comportements uniques dédiés à chaque espèce. Les références étrangères sont des inspirations fictionnelles, pas une prétention à reproduire exactement les traditions de chaque culture.

Le validateur de scène exige désormais la présence des sept identités mythiques. **Validation restante :** régénérer la scène dans Unity, vérifier les silhouettes, collisions, navigation, proportions et performances sur Android 4 Go. Aucun build ni test APK n'a été exécuté pour ce lot.

## Animations procédurales différenciées du bestiaire

- `MythicCreatureMotion` ajoute une animation légère à chaque espèce, sans Animator Controller ni clips externes.
- Bibiolona : mouvement de la queue ; Rapeto : respiration subtile de la carrure ; Kelibetratra et Kalanoro : mouvements plus nerveux ; Loup-garou : mouvement de tête ; Spectre : flottement vertical ; Gargouille : battement léger de l'aile.
- Les animations restent courtes et discrètes afin de préserver la lisibilité en combat et de limiter le coût CPU sur Android.
- Le validateur vérifie qu'un composant de mouvement spécifique accompagne chaque identité mythique générée.

**Limites :** ces mouvements sont des animations d'attente procédurales, pas encore des animations de marche, course, attaque, blessure ou mort. Ils ne remplacent pas des rigs 3D et animations de qualité finale. Vérifier les poses dans Unity, notamment les ailes de gargouille et les proportions sur les appareils Android modestes. Aucun build Unity ni APK n'a été exécuté pour ce lot.

## Animation de combat des ennemis

- `BasicEnemyAI` expose des états de lecture en lecture seule : préparation d'attaque, réaction à un impact et mort.
- `ProceduralHumanoidAnimator` utilise ces états pour préparer visuellement les coups, réagir brièvement aux impacts et adopter une posture de chute pendant le délai de disparition.
- Les mouvements de bras sont superposés à la locomotion existante, sans bloquer l'IA ni retarder la résolution des dégâts.
- Le validateur de scène contrôle la présence des animateurs procéduraux sur les créatures mythiques.

**Limites :** il s'agit de poses procédurales simples, pas encore de clips d'animation avec squelettes complets. La posture de mort reste limitée à la partie supérieure du corps. Les attaques spéciales propres à chaque espèce, les animations de bond/charge et les effets audio-visuels restent à développer. Vérifier le rendu et les éventuels conflits d'animation dans Unity avant de considérer ce lot comme validé en jeu. Aucun build Unity ou APK n'a été exécuté.

## Progression RPG et conséquences de la mort

- La progression visible `FrontierCharacterProgression` devient la référence pour les gains d'XP, les points de talent et les bonus de santé.
- Les combats hors ligne accordent de l'XP lorsqu'un ennemi est vaincu à proximité du joueur : récompense différenciée selon le style Agile, Équilibré ou Lourd, avec bonus de menace pour les créatures mythiques.
- Les objectifs d'expédition accordent une récompense d'XP une seule fois, au moment où chaque objectif est complété et sauvegardé.
- L'Endurance augmente désormais aussi la santé maximale (+4 PV par rang), sans remplir artificiellement la barre de vie lors de l'achat du talent.
- À 0 PV, le personnage entre dans l'état inconscient pendant 7 secondes. Le compagnon gardien peut le réanimer en 2,4 secondes s'il parvient à le rejoindre ; cette réanimation restaure environ 35 % de santé et laisse une contusion légère.
- Sans réanimation, le personnage est évacué vers la cour de l'infirmerie de la grande forteresse (point configuré à `(-70, 0, 15)`). Il revient avec 60 % de santé, une contusion sévère d'environ 150 secondes et 5 secondes de protection.
- L'écran d'inconscience explique le secours possible et l'évacuation. Les niveaux, XP et talents sont conservés.
- La mort prélève 20 % (arrondi à l'entier inférieur) des objets précieux transportés : artefacts anciens, données de recherche et pièces mécaniques. Nourriture, eau, médicaments, vêtements, outils, équipement et amélioration du sac sont conservés. En dessous de cinq unités d'un objet précieux, aucune unité de cette catégorie n'est perdue.

**Limites et sécurité :** ces transactions de progression et d'inventaire restent locales et hors ligne. Les gains XP de combat sont attribués si un ennemi meurt à moins de 40 m d'un joueur vivant ; l'attribution précise du dernier coup n'est pas encore suivie. Aucun sac de récupération au lieu du décès n'est encore créé. Le mode multijoueur ne doit pas réutiliser ces récompenses locales avant une validation serveur autoritaire. La scène doit être régénérée dans Unity pour enregistrer le point d'infirmerie, puis testée dans l'éditeur et sur Android. Aucun build Unity ou APK n'a été exécuté pour ce lot.


## Ciel vivant, météo et oiseaux

- Le cycle d'ambiance existant fait évoluer la lumière du soleil, l'éclairage ambiant, le brouillard, le vent et les averses locales.
- FrontierSkyAndBirdsController complète ce système avec un ciel qui se teinte progressivement au crépuscule et la nuit, puis retrouve sa teinte diurne.
- Des étoiles apparaissent pendant la phase nocturne ; des cinq bancs de nuages volumétriques simples dérivent lentement au-dessus des hauts plateaux.
- Six oiseaux en vol utilisent des silhouettes 3D très légères avec battement d'ailes procédural. Ils tournent autour du joueur pour donner de la vie au paysage, sans IA de navigation ni collisions.
- Des feuilles et poussières légères traversent la zone proche du joueur ; leur vitesse augmente avec la force du vent calculée par le cycle météo.
- Un état d'orage peut désormais apparaître dans la rotation météo : pluie plus dense, vent renforcé, nuages assombris, éclairs qui illuminent brièvement le monde et grondement de tonnerre généré localement sans fichier audio externe.
- Les formes sont générées à partir de primitives, sans textures ni modèles externes. Les nuages et oiseaux suivent le joueur pour rester visibles dans la zone explorée.
- Le validateur exige les deux contrôleurs d'atmosphère et de ciel sur le joueur.

**Limites et validation restante :** le ciel étoilé dépend du shader de skybox présent dans le projet ; si celui-ci ne possède pas les propriétés de teinte/exposition reconnues, les étoiles restent visibles mais la couleur du fond ne changera que partiellement. Les nuages sont des volumes décoratifs, pas un système météorologique volumétrique réaliste. Les éclairs sont des flashes globaux simples, et le tonnerre est un effet synthétique non spatialisé ; il ne simule pas encore la distance physique de l'orage. Vérifier le rendu, le cycle complet jour/nuit, la pluie, les performances et la transparence des nuages dans Unity sur le téléphone Android 4 Go. La scène doit être régénérée avec le menu Wild Frontier > Build First Playable Test Scene. Aucun build Unity ni APK n'a été exécuté.


## Aube, crépuscule et brume des hauts plateaux

- Les transitions autour du lever et du coucher du soleil reçoivent une teinte dorée/orangée légère sur la lumière directionnelle.
- Une fine brume supplémentaire apparaît près de l'horizon à l'aube et au crépuscule, puis se dissipe automatiquement ; elle se superpose au brouillard météo sans remplacer la pluie ou l'orage.
- Le calcul repose sur le cycle jour/nuit existant, sans nouvel objet, particule ou recherche de scène : coût CPU et mémoire quasi nul.

**Limites :** cette passe enrichit l'ambiance générale des hauts plateaux ; elle ne constitue pas encore des climats régionaux séparés pour la côte Est humide, le Sud sec ou les zones littorales. Le rendu dépend du réglage de brouillard et de lumière de la scène et doit être vérifié dans Unity sur Android. Aucun build Unity ni APK n'a été exécuté.


## Climats régionaux de Madagascar — profils configurables

- Le contrôleur météo expose quatre profils : hauts plateaux, forêt humide de l'Est, terres sèches du Sud et littoral.
- Chaque profil module le brouillard, sa teinte, le vent et l'intensité de pluie sans remplacer le cycle météo global ni créer de nouveaux émetteurs.
- Le profil des hauts plateaux conserve les valeurs de référence. L'Est favorise humidité et pluie ; le Sud réduit fortement la pluie et la brume ; le littoral renforce le vent et la brume bleutée.
- La méthode SetRegion permet au futur système de zones du monde de changer de climat à l'entrée d'une région. Les valeurs sont recalculées depuis la météo de base, sans accumulation de multiplicateurs.

**Limites :** les profils sont disponibles dans le code, mais aucun déclencheur géographique n'est encore relié aux régions de la carte. La végétation, les sons et les températures régionales ne changent pas encore. Les réglages doivent être équilibrés dans Unity et testés sur Android ; aucun build ni APK n'a été exécuté.


## Zones climatiques automatiques — intégration à la carte

- Trois volumes de déclenchement invisibles sont générés dans la scène : forêt humide du Nord-Ouest, terres sèches du Sud-Est et zone côtière sur la bordure Est.
- À l'entrée du joueur, le volume applique le profil régional correspondant. À la sortie, le climat revient aux hauts plateaux, sauf si un autre collider du personnage est encore dans le volume.
- Les déclencheurs sont des SphereCollider sans rendu ni particules supplémentaires. Le changement de profil réutilise le cycle météo existant.
- Le validateur de scène compte maintenant les zones climatiques et signale si l'une des trois zones attendues manque.

**Limites :** les volumes sont des zones prototypes approximatives, pas encore des frontières géographiques précises ; la région côtière est représentée par la bordure Est de la carte. Il faudra tester les entrées/sorties et le déplacement entre régions dans Unity. Aucun build Unity, test de scène ou APK n'a été exécuté.
