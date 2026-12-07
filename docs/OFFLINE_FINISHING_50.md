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
