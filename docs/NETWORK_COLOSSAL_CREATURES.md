# Réplication réseau des créatures colossales

## Mise en place Unity
1. Sur la racine de chaque créature colossale, ajouter **NetworkObject**, **ColossalCreatureCombat** et **NetworkColossalCreatureCombat**.
2. Ajouter les composants **ColossalWeakPointHitbox** et leurs colliders Trigger sur les points faibles (Head, Eyes, Joints, Limbs, ExposedCore).
3. La créature doit être instanciée et spawné par le serveur/host avec un prefab réseau enregistré dans le NetworkManager. Une créature simplement présente localement dans une scène non synchronisée n'est pas partagée entre joueurs.
4. Le joueur doit attaquer via le contrôleur de mêlée existant. En ligne, le client envoie une demande et le serveur choisit le point faible correspondant le plus proche, puis vérifie distance, orientation, obstruction et cadence avant d'appliquer les dégâts.

## Autorité et limites
- Santé, phase, stagger, exposition du cœur et défaite sont répliqués depuis le serveur.
- Le client ne modifie plus directement la santé locale d'une créature colossale réseau.
- Les dégâts demandés sont plafonnés et soumis à une validation serveur de proximité/visibilité et à une cadence.
- La validation actuelle est une première barrière, pas un anti-triche complet : le déplacement du joueur reste owner-authoritative et doit être validé côté serveur.
- L'attaque lourde n'est pas encore reliée à une commande mobile distincte. Les attaques à distance, grappins, animations/VFX synchronisés, loot partagé et persistance serveur restent à intégrer.
- Aucun build Unity, test multijoueur réel ou APK n'a été exécuté dans cette modification.
