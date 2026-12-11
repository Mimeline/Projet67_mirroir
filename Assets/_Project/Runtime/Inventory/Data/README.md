# Data

Ce qui se lit à partir du catalogue et de la sauvegarde pour l'inventaire, sans appel au serveur. Namespace `Project.Inventory.Data`.

- `InventoryCatalog.cs` : `Entries(state)` lit l'onglet `Items` et le croise avec la sauvegarde, `Collected(entries)` compte les items vus. Un libellé vide du Sheet devient « Lorem ipsum ».
- `InventoryOwned.cs` : `IsSeen(data, id)` (clé `seen`) et `Quantity(data, id)` (clé `items`) lus dans la sauvegarde.
- `InventoryEntry.cs` : un item tel qu'il s'affiche (`id`, `seen`, `name`, `rarity`, `quantity`).
