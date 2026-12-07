# WILD FRONTIER — 50 lots de finition hors ligne

Ce registre est le plan de fermeture de la version hors ligne. Un lot n'est déclaré **terminé** qu'après modification du dépôt, compilation Unity et vérification en jeu. Les éléments non vérifiés restent explicitement ouverts.

## A. Sauvegarde et intégrité des données
1. **Terminé —** Borner et assainir les quantités d'objets et le niveau du sac au chargement.
2. **Terminé —** Refuser la fabrication d'un bandage si le poids final dépasse la capacité du sac.
3. À faire — Versionner et migrer proprement toutes les données locales.
4. À faire — Écrire les sauvegardes de façon atomique avec copie de secours.
5. À faire — Détecter les sauvegardes corrompues sans bloquer le lancement.
6. À faire — Sauvegarder les ressources du joueur et l'équipement dans un état cohérent.
7. À faire — Persister les points de repos et lieux de réapparition.
8. À faire — Persister les coffres, caches fouillées et objets déjà ramassés.
9. À faire — Empêcher les duplications lors d'une interruption pendant une transaction.
10. À faire — Ajouter une option de réinitialisation locale avec confirmation.

## B. Survie et santé
11. **Terminé —** Valider la fatigue sauvegardée et les paramètres de fatigue contre NaN/Infinity et les valeurs extrêmes.
12. **Terminé —** Sauvegarder la fatigue à la pause, perte de focus, fermeture et désactivation.
13. À faire — Vérifier les transitions faim/soif critique et leurs dégâts.
14. À faire — Vérifier que manger et boire réinitialisent correctement l'état critique.
15. À faire — Ajouter un vrai cycle de sommeil avec durée et récupération.
16. À faire — Relier repos, tente, abri et feu de camp à la récupération.
17. À faire — Finaliser blessures, soins, médicaments et effets persistants.
18. À faire — Équilibrer froid, pluie, vent, vêtements et exposition.
19. À faire — Vérifier que la mort ne détruit jamais la dernière sauvegarde valide.
20. À faire — Ajouter un écran de mort/réapparition clair et non bloquant.

## C. Inventaire, fabrication et expéditions
21. À faire — Contrôler le poids après chaque recette, récompense et dépôt.
22. À faire — Uniformiser les limites de piles et les messages de refus.
23. À faire — Ajouter le transfert coffre-sac avec transaction sûre.
24. À faire — Vérifier toutes les recettes et leurs coûts.
25. À faire — Rendre les objets équipés visibles sur le personnage.
26. À faire — Finaliser les sacs, tentes, outils et emplacements d'équipement.
27. À faire — Faire perdre ou protéger le butin selon les règles de mort choisies.
28. À faire — Finaliser le ravitaillement et le dépôt des bataillons d'exploitation.
29. À faire — Générer des récompenses cohérentes par zone et niveau de risque.
30. À faire — Empêcher de fouiller deux fois une même cache.

## D. Monde ouvert et IA hors ligne
31. À faire — Vérifier les limites de carte, collisions et zones accessibles.
32. À faire — Vérifier les routes, chemins, rivières, falaises et transitions de terrain.
33. À faire — Stabiliser le spawn/despawn des créatures selon distance et visibilité.
34. À faire — Vérifier navigation et récupération des ennemis bloqués.
35. À faire — Équilibrer détection, poursuite, attaque, recherche et abandon.
36. À faire — Ajouter des comportements de repos et patrouille aux créatures.
37. À faire — Vérifier les PNJ, gardes, factions et réactions aux menaces.
38. À faire — Finaliser les événements dynamiques hors ligne.
39. À faire — Garantir que les lieux explorés restent dans leur état sauvegardé.
40. À faire — Vérifier les expéditions, objectifs, retours et dépôts en boucle complète.

## E. Contrôles, rendu et stabilité Android
41. À faire — Tester les commandes tactiles sur plusieurs formats d'écran.
42. À faire — Corriger glissement, jitter, pieds qui traversent le sol et rotations brusques.
43. À faire — Vérifier les animations de déplacement, combat, interaction et repos.
44. À faire — Vérifier caméra, collisions, occlusion et transitions intérieur/extérieur.
45. À faire — Optimiser LOD, ombres, effets et densité des objets pour Android.
46. À faire — Éviter les allocations et pics CPU/GPU pendant l'exploration.
47. À faire — Vérifier le comportement thermique et la mémoire sur appareils modestes.
48. À faire — Tester reprise après appel, verrouillage écran et fermeture forcée.
49. À faire — Réaliser une session longue sans fuite mémoire, blocage ou perte de progression.
50. À faire — Produire et tester un APK hors ligne installable avant d'ouvrir le chantier multijoueur.

## Critère de fermeture
La version hors ligne n'est pas déclarée finalisée tant que les 50 lots ne sont pas vérifiés, que le projet ne compile pas sous la version Unity cible et qu'un APK Android réel n'a pas passé les tests de lancement, sauvegarde, reprise et session prolongée. Le multijoueur reste reporté jusque-là.


## Série de 50 retouches techniques enregistrées sur `dev`

Ces 50 retouches ont été écrites dans le dépôt et réparties en 10 commits successifs. Elles constituent du durcissement de code, pas la validation fonctionnelle des 50 lots ci-dessus. Contrôle statique effectué : les 10 fichiers modifiés ont des délimiteurs équilibrés. **Compilation Unity, tests Play Mode et test APK restent à faire.**

1. Assainissement de l'intervalle de sauvegarde locale contre NaN/Infinity.
2. Assainissement du seuil de déplacement avant sauvegarde.
3. Vérification de la santé maximale avant restauration.
4. Restauration de l'état activé/désactivé initial du CharacterController.
5. Vérification de l'angle vertical avant écriture de la position.
6. Ajout d'un contrôle numérique commun pour les coordonnées et paramètres de sauvegarde.
7. Protection des réglages de sauvegarde lors de l'édition dans Unity.
8. Protection du compteur d'objectifs contre les entrées nulles.
9. Génération d'un identifiant de mission de secours.
10. Génération d'un titre de mission de secours.
11. Ignorer les missions nulles lors de la création du résumé.
12. Refuser les quantités de récupération nulles ou négatives.
13. Ignorer les objectifs invalides pendant la progression.
14. Recherche d'identifiant de mission sans déréférencer une entrée nulle.
15. Nettoyage de l'identifiant d'un dépôt lors de sa configuration.
16. Nettoyage du nom affiché du dépôt.
17. Ignorer les entrées de butin nulles ou avec enum invalide.
18. Réparer les quantités de butin absentes d'une cache déjà générée.
19. Neutraliser les entrées de butin invalides pendant la génération.
20. Validation centralisée de la configuration des caches.
21. Protection du compteur de contribution contre les valeurs négatives.
22. Bornage du total affiché dans la réserve de la forteresse.
23. Dimension minimale du déclencheur du dépôt.
24. Bornage des quantités stockées par ressource.
25. Protection du total de contribution contre le dépassement d'entier.
26. Validation des distances et durées du feu de camp.
27. Plafond de combustible pour éviter une réserve infinie.
28. Refus de traiter l'eau avec un état de combustible invalide.
29. Coût de combustible explicite pour cuire un repas.
30. Déduction du combustible uniquement après cuisson réussie.
31. Persistance locale de l'emplacement de la tente déployée.
32. Restauration de la tente au redémarrage hors ligne.
33. Validation des coordonnées sauvegardées de la tente.
34. Suppression propre des données de tente lors du rangement.
35. Normalisation des seuils de blessure.
36. Cohérence entre seuil critique et seuil blessé.
37. Protection du calcul de ratio de santé contre les valeurs non finies.
38. Bornage de la vitesse, accélération et rotation de navigation.
39. Vérification de l'agent avant mise à jour de poursuite.
40. Réinitialisation de la destination lorsque la cible sort de portée.
41. Enregistrement de la destination uniquement si SetDestination réussit.
42. Nettoyage du chemin de navigation à la désactivation.
43. Garde contre un agent de navigation désactivé.
44. Validation des paramètres du déplacement du joueur.
45. Bornage des multiplicateurs de progression d'endurance.
46. Repli de direction lorsque la caméra pointe verticalement.
47. Réduction des valeurs non valides dans les réglages de déplacement.
48. Adaptation du taux d'images pour les appareils Android à mémoire modeste.
49. Abaissement de la qualité lorsque Android signale une mémoire faible.
50. Désabonnement propre de l'événement mémoire faible à la désactivation.



## Progression technique suivante (branche `dev`)

Modifications additionnelles enregistrées après la série des 50 retouches :
- Assainissement des besoins faim/soif avant chaque simulation et sauvegarde ; rejet des restaurations contenant des valeurs non finies.
- Protection de l'exposition à la pluie contre des valeurs invalides et notification lors de l'entrée/sortie d'un abri.
- Persistance locale de la position, de l'orientation et du combustible restant du feu de camp ; sauvegarde périodique et à la pause/fermeture.
- Déduction du combustible après cuisson ou purification, puis sauvegarde immédiate de la réserve restante.
- Libération des matériaux runtime de la tente et du feu de camp au rangement/destruction ; orientation de placement horizontale même si la caméra regarde vers le haut.
- Initialisation répétée des HUD faim/soif et fieldcraft sans recréer des contrôles en doublon.
- Récupération de fatigue sous tente/abri uniquement lorsque le personnage reste immobile.

Contrôles statiques réalisés sur les fichiers récupérés depuis `dev`. Ces changements ne sont pas encore validés par compilation Unity, test Play Mode ou APK. La persistance des objets reste locale à l'appareil et n'est pas synchronisée entre plusieurs joueurs.


## Persistence hardening — continuation (7 December 2026)

- Expedition caches now store each loot entry under a stable authored identifier instead of relying only on its array index. Reordering loot entries no longer transfers saved quantities to another resource.
- Existing prototype cache saves are migrated from the legacy index-based keys when the new stable key is first loaded.
- Cache site and entry identifiers are normalized before being used as PlayerPrefs key segments; duplicate entry identifiers are disambiguated within the cache.
- Initial loot generation now writes the generated entry values as one PlayerPrefs batch rather than forcing a disk flush for every entry.
- Player position saving validates the complete position/yaw snapshot before writing any of its fields, preventing an invalid yaw from partially overwriting the last valid save.

These are code-level persistence safeguards. They still require Unity compilation, Play Mode restart tests, and Android device verification before they can be marked as runtime-validated.
