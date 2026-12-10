# Sales

Les ventes du joueur : mettre une voiture en vente avec un prix, voir l'offre d'un acheteur dans la pièce Vente, et l'accepter.

- `Sales.cs` : `All` et `Find(car)` (lecture de la clé `sales` de la sauvegarde), `Select(car)` (la voiture désignée pour les écrans de vente), `List(car, price)` (`POST /sales/list`) et `Accept(car, buyer)` (`POST /sales/accept`). Chaque route renvoie la sauvegarde complète, appliquée par `SaveSync`.
- `Requests/` : les corps des deux routes.
- `Rows/` : les lignes de la pièce Vente (`SaleRowView`, `SaleSee`, `SaleAccept`).
- `Screens/` : les écrans de la vente (`SaleStart` sur la fiche, `PriceChoice` sur l'écran prix, `OfferDetail` sur l'écran offre-1).

Pourquoi : elle a demandé, depuis la fiche d'une voiture du garage, de la mettre en vente avec le choix du prix, puis de voir l'offre d'un acheteur dans l'onglet Vente.
