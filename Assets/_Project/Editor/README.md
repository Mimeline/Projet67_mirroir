# Editor

Assembly éditeur seule (`Project.Editor`, référence `Project.Runtime`). Elle ne part pas dans le jeu.

- `Wiring/` : les scripts qui branchent les écrans de box, l'inventaire et la pièce garage dans les prefabs et la scène.
- `Server/` : l'adresse du serveur de jeu pour les essais dans l'éditeur (`SERVER_URL` de `.tools/config.env`, la prod par défaut).

Lancement du reste : Unity en mode batch avec `-executeMethod Project.Editor.Wiring.Wire.Run`.
