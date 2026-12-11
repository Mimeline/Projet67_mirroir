# Sales

Les écrans de la vente d'une voiture.

- `prix.prefab` (`pageName` : `prix`) : le prix choisi.
- `offres.prefab` (`offres`) : les offres reçues.
- `offre-1.prefab` (`offre-1`) : le détail d'une offre.

`offres` est lu par `OfferList` et `offre-1` par `OfferDetail` : acheteurs, prix et nom viennent de la vente désignée. Le bouton `Continuer`, `Accepter` et `Refuser` de `offre-1` ne font qu'afficher un état, sans appel au serveur (décision de la nuit, à valider par Selixy : laissés tels quels).
