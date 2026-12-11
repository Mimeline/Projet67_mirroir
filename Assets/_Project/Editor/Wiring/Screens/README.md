# Screens

Un fichier par écran câblé.

- `Box/` : `box.prefab`.
- `RevealWiring.cs` : `revelation.prefab` ; relie les sept textes.
- `Fin/` : `fin.prefab`.
- `Inventory/` : `inventaire.prefab` (`InventoryWiring` crée l'écran et relie `InventoryScreen`, `InventoryCardWiring` construit la carte modèle).
- `Garage/` : `Room Garage.prefab` (`GarageWiring`), avec `-executeMethod Project.Editor.Wiring.Screens.Garage.GarageWiring.Apply`.
