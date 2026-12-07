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

## Ordre de réalisation

1. Stabiliser le prototype de déplacement, caméra, collisions et animations.
2. Définir le modèle réseau et le serveur autoritaire.
3. Implémenter connexion, sessions, apparition des joueurs et réplication.
4. Ajouter sauvegarde et restauration persistantes côté serveur.
5. Synchroniser interactions, inventaire, objets, combat et activités.
6. Ajouter groupes, chat, économie et événements partagés.
7. Tester charge réseau, reconnexion, sécurité et performances sur Android.

## État réel actuel

La branche `dev` contient un prototype Unity essentiellement local/hors ligne. Le multijoueur, le serveur persistant et la synchronisation décrits ci-dessus sont des objectifs de développement, pas des fonctionnalités déjà validées. Aucun APK multijoueur fonctionnel n'est confirmé à ce stade.
