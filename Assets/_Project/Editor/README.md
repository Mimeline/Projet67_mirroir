# Editor

Assembly éditeur seule (`Project.Editor`, référence `Project.Runtime`). Elle ne part pas dans le jeu.

- `Wiring/` : le script qui branche les écrans de box et l'inventaire dans les prefabs et la scène.
- `GarageWiring.cs` : branche la pièce garage (`Room Garage.prefab`) sur `Garage/`, avec `-executeMethod Project.Editor.GarageWiring.Apply`.

Lancement du reste : Unity en mode batch avec `-executeMethod Project.Editor.Wiring.Wire.Run`.
