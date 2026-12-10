# Boxes

La réserve de box du joueur : les box reçues (le cadeau du tuto) et leur ouverture une à une.

- `Stock.cs` : `Count` (clé `boxes` de la sauvegarde), `Opening`, `HasNext`, `Begin()`, `End()`. Quand l'écran `revelation` s'ouvre pendant une ouverture de la réserve, il demande `POST /boxes/open` : le serveur retire une box et renvoie la sauvegarde.
- `StockReply.cs` : la réponse de cette route.
- `StockNext.cs` : sur le bouton « Terminer » de l'écran de fin : s'il reste des box, rouvre l'écran des cartons, sinon revient à la pièce Box.
- `ShopOffer.cs` : sur chaque offre de la boutique de box ; la toucher ouvre l'écran `item-buy`, le confirmer ouvre la box.

## Pourquoi

- Elle a dit : le cadeau du tuto est un pack de 3 box, qu'on ouvre. Le serveur tient la réserve ; le jeu ne l'écrit jamais.
