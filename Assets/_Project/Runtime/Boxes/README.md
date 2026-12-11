# Boxes

La réserve de box du joueur : les box reçues (le cadeau du tuto), leur ouverture et ce qui en sort.

- `Stock.cs` : `Count` (clé `boxes` de la sauvegarde), `Opening`, `HasNext`, `Begin()`, `End()`. Le serveur retire la box à l'ouverture, faite par l'écran des cartons.
- `StockNext.cs` : sur le bouton « Terminer » de l'écran de fin : envoie les choix (`resolve`), puis, avec la roue pendant l'appel et un texte d'erreur en cas d'échec, s'il reste des box, rouvre l'écran des cartons, sinon revient à la pièce Box. Si le serveur répond `no_opening` (rien à résoudre), il relit la sauvegarde (sinon l'ancien tirage resterait affiché à la box suivante) puis quitte vers la pièce sans rouvrir de box : c'est le choix le plus sûr, il évite de reboucler sur l'écran des cartons.
- `ShopOffer.cs` : sur chaque offre de la boutique de box ; la toucher ouvre l'écran `item-buy`, le confirmer pose la source `shop` et ouvre la box.
- `Opening/` : l'ouverture elle-même (tirage affiché sur les écrans `box`, `revelation` et `fin`), voir son README.

## Pourquoi

- Elle a dit : le cadeau du tuto est un pack de 3 box, qu'on ouvre. Le serveur tient la réserve ; le jeu ne l'écrit jamais.
