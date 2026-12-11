# Garage

La pièce garage affiche les voitures de la sauvegarde (`SaveState.data.cars`).

- `GarageRoom.cs` : sur `Room Garage`. Charge l'onglet `Cars` du Sheet (`SheetStore.Load`), place chaque voiture dans la place `slots[slot - 1]` (le serveur numérote les places à partir de 1) et se rafraîchit à chaque `SaveSync.Changed`. L'objet `empty` s'affiche quand `cars` est vide.
- `GarageSlot.cs` : sur `GarageLevel 1` et `GarageLevel 2` (champs `nameLabel`, `rarityLabel`, `stateLabel`). Une place sans voiture est masquée.
- `GarageLabels.cs` : le nom vient de `OpeningCatalog.CarName` (onglet `Cars`) ; rareté et état viennent de la sauvegarde. Les mots sont ceux déjà présents dans le prefab : `common` Commune, `rare` Rare, `damaged` Cassée, `wreck` Épave. Les autres valeurs (`epic`, `new`) n'ont pas de mot dans le projet : « Lorem ipsum » (`InventoryCatalog.Missing`).

Le branchement dans `Room Garage.prefab` se fait par `Project.Editor.Wiring.Screens.Garage.GarageWiring.Apply` (dans `Editor/Wiring/Screens/Garage/`), qui retire aussi les textes des voitures factices.

## Pourquoi

- Décision de la nuit, à valider par Selixy : le garage lit la sauvegarde comme l'inventaire (`Inventory/`) ; texte manquant en « Lorem ipsum ».
- La fiche (`Screens/Garage/fiche.prefab`) reste figée : non traitée dans ce lot.
