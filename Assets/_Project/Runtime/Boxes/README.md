# Boxes

La réserve de box du joueur : les box reçues (le cadeau du tuto), leur ouverture et ce qui en sort.

- `Stock.cs` : `Count` (clé `boxes` de la sauvegarde), `Opening`, `HasNext`, `Begin()`, `End()`. Le serveur retire la box à l'ouverture, faite par l'écran des cartons.
- `StockNext.cs` : sur le bouton « Terminer » de l'écran de fin : envoie les choix (`resolve`), puis, au succès, valide l'étape du tuto dont le lieu est `fin` (`EventCursor.AdvanceAt`, comme `PriceChoice` sur `/sales/list`) ; ensuite, avec la roue pendant l'appel et un texte d'erreur en cas d'échec, s'il reste des box, rouvre l'écran des cartons, sinon revient à la pièce Box. L'appel est suivi par `EventGate` (une erreur n'avance pas l'étape du tuto). Si le serveur répond `invalid_choice`, il relit la sauvegarde et rouvre la révélation, qui reconstruit l'écran de fin (sans voiture, elle ouvre `fin` d'elle-même) ; sans tirage dans la sauvegarde, il quitte vers la pièce. Si le serveur répond `no_opening` (rien à résoudre), il relit la sauvegarde (sinon l'ancien tirage resterait affiché à la box suivante) puis quitte vers la pièce sans rouvrir l'écran des cartons.
- `ShopOffer.cs` : sur chaque offre de la boutique de box ; la toucher ouvre l'écran `item-buy`, le confirmer pose la source `shop` et ouvre la box.
- `Opening/` : l'ouverture elle-même (tirage affiché sur les écrans `box`, `revelation` et `fin`), voir son README.

## Pourquoi

- D35 (décision de la nuit) : `scrap_fin` et `repair_fin` se valident au succès de `/boxes/resolve`, sans dépendre du seul `Hand.Finished`.
- Elle a dit : le cadeau du tuto est un pack de 3 box, qu'on ouvre. Le serveur tient la réserve ; le jeu ne l'écrit jamais.
