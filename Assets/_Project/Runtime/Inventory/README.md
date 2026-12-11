# Inventory

L'écran `inventaire` : la collection d'items qui se dévoile. Chaque item du catalogue (onglet `Items` du Sheet) apparaît en carte ; un item déjà vu montre son nom, sa rareté et sa quantité, un item non vu montre sa silhouette et des `?`. Un compteur indique combien d'items sont collectés.

- `Data/` : le catalogue croisé avec la sauvegarde (`InventoryCatalog`, `InventoryOwned`, `InventoryEntry`), voir son README.
- `InventoryCard.cs` : une carte de la grille (`nameLabel`, `rarityLabel`, `quantityLabel`, `silhouette`), posée sur le modèle de carte.
- `InventoryScreen.cs` : sur l'écran `inventaire`. Charge l'onglet `Items` (`SheetStore.Load`), copie le modèle `template` par item dans `grid`, met à jour `counter` (« x/y collectés ») et se rafraîchit à chaque `SaveSync.Changed`. Roue (`loading`) pendant la lecture du Sheet, objet `empty` quand le catalogue est vide. Aucun bouton n'ouvre l'écran : son emplacement n'est pas encore décidé. `InventoryScreen.Open()` ouvre l'écran par `ScreenRouter.Instance.Open(ScreenName)`.

## Pourquoi

- Elle a dit : un écran d'inventaire, une collection d'items qui se dévoile.
