# Sales

Les écrans de la vente d'une voiture.

- `prix.prefab` (`pageName` : `prix`) : le prix choisi.
- `offres.prefab` (`offres`) : les offres reçues.
- `offre-1.prefab` (`offre-1`) : le détail d'une offre.

`offres` est lu par `OfferList` et `offre-1` par `OfferDetail` : acheteurs, prix et nom viennent de la vente désignée. `prix` porte aussi `PriceCar` (nom de la voiture désignée). Dans `offre-1`, `Accepter` porte `SaleAccept` (route `/sales/accept`, roue et erreur). `Continuer` et `Refuser` ne font qu'afficher un état, sans appel au serveur : le serveur n'a pas de route de refus.
