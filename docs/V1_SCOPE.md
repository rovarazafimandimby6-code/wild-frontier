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

## État de la survie

Le prototype possède déjà un inventaire de ressources, des blessures, des soins et des ennemis. Une première boucle de faim et de soif est ajoutée au personnage. La fatigue, la température, les abris utilisables, le feu de camp, la cuisine, l'eau à purifier et les comportements de menace avancés restent à développer et à tester.

## État réel actuel

La branche `dev` contient un prototype Unity essentiellement local/hors ligne. Le multijoueur, le serveur persistant et la synchronisation décrits ci-dessus sont des objectifs de développement, pas des fonctionnalités déjà validées. Aucun APK multijoueur fonctionnel n'est confirmé à ce stade.
