# Inventory

L'écran `inventaire` : la collection d'items qui se dévoile. Chaque item du catalogue (onglet `Items` du Sheet) apparaît en carte ; un item déjà vu montre son nom, sa rareté et sa quantité, un item non vu montre sa silhouette et des `?`. Un compteur indique combien d'items sont collectés.

- `Inventory.cs` : `Entries(state)` lit l'onglet `Items` et le croise avec la sauvegarde, `Collected(entries)` compte les items vus. Un libellé vide du Sheet devient « Lorem ipsum ».
- `InventoryOwned.cs` : `IsSeen(data, id)` (clé `seen`) et `Quantity(data, id)` (clé `items`) lus dans la sauvegarde.
- `InventoryEntry.cs` : un item tel qu'il s'affiche (`id`, `seen`, `name`, `rarity`, `quantity`).
- `InventoryCard.cs` : une carte de la grille (`nameLabel`, `rarityLabel`, `quantityLabel`, `silhouette`), posée sur le modèle de carte.
- `InventoryScreen.cs` : sur l'écran `inventaire`. Charge l'onglet `Items` (`SheetStore.Load`), copie le modèle `template` par item dans `grid`, met à jour `counter` (« x/y collectés ») et se rafraîchit à chaque `SaveSync.Changed`. `InventoryScreen.Open()` ouvre l'écran par `ScreenRouter.Instance.Open("inventaire")`.

## Pourquoi

- Elle a dit : un écran d'inventaire, une collection d'items qui se dévoile.
