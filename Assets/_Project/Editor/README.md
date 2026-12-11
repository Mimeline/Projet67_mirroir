# Editor

Assembly éditeur seule (`Project.Editor`, référence `Project.Runtime`). Elle ne part pas dans le jeu.

- `Wiring/` : le script qui branche les écrans de box et l'inventaire dans les prefabs et la scène.

Lancement : `/data/nuit/compile.sh -executeMethod Project.Editor.Wiring.Wire.Run`, puis lire `/data/nuit/compile.log`.
