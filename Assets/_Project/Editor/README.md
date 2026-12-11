# Editor

Assembly éditeur seule (`Project.Editor`, référence `Project.Runtime`). Elle ne part pas dans le jeu.

- `Wiring/` : les scripts qui branchent les écrans de box, l'inventaire et la pièce garage dans les prefabs et la scène.

Lancement du reste : Unity en mode batch avec `-executeMethod Project.Editor.Wiring.Wire.Run`.
