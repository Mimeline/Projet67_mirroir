# Sales

Les ventes du joueur : mettre une voiture en vente avec un prix, voir l'offre d'un acheteur dans la pièce Vente, et l'accepter.

- `Sales.cs` : `All` et `Find(car)` (lecture de la clé `sales` de la sauvegarde), `Select(car)` (la voiture désignée pour les écrans de vente), `StartPrice(price)` (le texte « Prix de départ : … coins »).
- `SalesCalls.cs` : `List(car, price)` (`POST /sales/list`) et `Accept(car, buyer)` (`POST /sales/accept`) avec leurs corps JSON, appliquées par `SaveCalls` ; les écrans les appellent par `ActionRun` (`Common/Actions/`).
- `SaleNames.cs` : le nom d'une voiture mise en vente. La vente ne garde que l'identifiant de la voiture, qui sort de `cars` : le nom (onglet `Cars` du Sheet) est retenu quand la voiture est choisie pour la vente (`SaleStart`). Sans nom retenu : « Lorem ipsum » (`InventoryCatalog.Missing`). Il est à la racine parce que `Rows/` et `Screens/` le lisent, ce qui évite un cycle entre eux.
- `Rows/` : les lignes de la pièce Vente (`SaleRowView`, `SaleSee`, `SaleAccept`, `SaleSummary`). `Rows/` ouvre des écrans de `Screens/` ; `Screens/` n'appelle pas `Rows/`.
- `Screens/` : les écrans de la vente (`SaleStart` sur la fiche, `PriceChoice` et `PriceCar` sur l'écran prix, `OfferList` et `OfferDetail`). `Accepter` de `offre-1` porte `SaleAccept`.

Pourquoi : elle a demandé, depuis la fiche d'une voiture du garage, de la mettre en vente avec le choix du prix, puis de voir l'offre d'un acheteur dans l'onglet Vente. Décision de la nuit, à valider par Selixy : l'échec d'une vente s'affiche par un objet d'erreur « Lorem ipsum ».
