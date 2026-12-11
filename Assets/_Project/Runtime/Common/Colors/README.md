# Colors

- `Palette` : les couleurs du jeu en un seul endroit. `Gold` (FFC531), `Secondary` (5D6577), `Error` (FF4D3A), `Gems` (2FA8FF, le bleu des gems), `Item` (AAB3C5), `Good` (5FD068), `OnGold` (1D1406, le libellé sur le doré) et `OnSecondary` (blanc, le libellé sur le secondaire). Toutes sauf `OnSecondary` sont écrites en hexadécimal par `Hex`.
- `StateColor` : la couleur d'un état d'élément de la voiture, `TryOf("good" | "worn" | "bad")`. La révélation colore chaque tag d'élément avec.

## Pourquoi

- Une couleur est écrite une seule fois ; le code et les scripts d'éditeur la référencent.
- Couleurs d'état : décision de la nuit, à valider par Selixy. `good` prend le vert déjà présent dans la révélation (5FD068), `worn` le doré, `bad` le rouge d'erreur ; aucune teinte nouvelle.
