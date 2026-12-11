# Garage

La pièce garage affiche les voitures de la sauvegarde (`SaveState.data.cars`).

- `GarageRoom.cs` : sur `Room Garage`. Charge l'onglet `Cars` du Sheet (`SheetStore.Load`), place chaque voiture dans la place `slots[slot - 1]` (le serveur numérote les places à partir de 1) et se rafraîchit à chaque `SaveSync.Changed`. L'objet `empty` (texte en 18, posé à la place de la première voiture) s'affiche quand `cars` est vide ; `lastPlace` (`GarageLevel 3`, sans voiture associée) ne s'affiche que s'il y a au moins une voiture.
- `GarageSlot.cs` : sur `GarageLevel 1` et `GarageLevel 2` (champs `nameLabel`, `rarityLabel`, `stateLabel`). Une place sans voiture est masquée.
- `GarageLabels.cs` : le nom vient de `OpeningCatalog.CarName` (onglet `Cars`), « Lorem ipsum » s'il manque. Rareté et état viennent de la sauvegarde et se traduisent par `Common/Labels/CarLabels` (table unique, partagée avec la révélation et la fin) ; leurs tags prennent la largeur du texte (`TagLabel`).

Le branchement dans `Room Garage.prefab` se fait par `Project.Editor.Wiring.Screens.Garage.GarageWiring.Apply` (dans `Editor/Wiring/Screens/Garage/`), qui retire aussi les textes des voitures factices.

## Pourquoi

- Décision de la nuit, à valider par Selixy : le garage lit la sauvegarde comme l'inventaire (`Inventory/`) ; texte manquant en « Lorem ipsum ».
- La fiche (`Screens/Garage/fiche.prefab`) reste figée : non traitée dans ce lot.
