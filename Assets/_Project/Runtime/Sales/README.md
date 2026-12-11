# Sales

Les ventes du joueur : mettre une voiture en vente avec un prix, voir l'offre d'un acheteur dans la pièce Vente, et l'accepter.

- `Sales.cs` : `All` et `Find(car)` (lecture de la clé `sales` de la sauvegarde), `Select(car)` (la voiture désignée pour les écrans de vente), `StartPrice(price)` (le texte « Prix de départ : … coins »).
- `SalesCalls.cs` : `List(car, price)` (`POST /sales/list`), `Accept(car, buyer)` (`POST /sales/accept`), appliquées par `SaveCalls`, et `Run`, qui entoure un appel de la roue, du bouton désactivé et de l'objet d'erreur ; l'appel passe par `EventGate.Watch` : une étape du tuto touchée sur ce bouton n'avance pas s'il échoue.
- `Requests/` : les corps des deux routes.
- `Rows/` : les lignes de la pièce Vente (`SaleRowView`, `SaleSee`, `SaleAccept`).
- `Screens/` : les écrans de la vente (`SaleStart` sur la fiche, `PriceChoice` sur l'écran prix, `OfferDetail` sur l'écran offre-1).

Pourquoi : elle a demandé, depuis la fiche d'une voiture du garage, de la mettre en vente avec le choix du prix, puis de voir l'offre d'un acheteur dans l'onglet Vente. Décision de la nuit, à valider par Selixy : l'échec d'une vente s'affiche par un objet d'erreur « Lorem ipsum ».
