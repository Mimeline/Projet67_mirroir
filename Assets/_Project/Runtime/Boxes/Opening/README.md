# Opening

L'ouverture d'une box : le tirage du serveur (`opening` de la sauvegarde) affiché sur les écrans `box`, `revelation` et `fin`, à la place des maquettes.

- `OpenSource.cs` : la source de la prochaine ouverture. `Set(source)` est posé par la boutique (`shop`) avant d'ouvrir la box ; `Take()` rend `stock` si la box vient de la réserve, sinon la source posée, sinon `free` (la pièce Box).
- `OpeningApi.cs` : `Open(source)` appelle `POST /boxes/open` ; `Resolve()` appelle `POST /boxes/resolve` avec les choix de l'écran de fin, et renvoie le code d'erreur (`null` si tout est passé). Si le serveur répond `garage_full`, la voiture passe en recyclage et l'envoi est refait.
- `Data/` : lecture du tirage, des noms du Sheet, des choix et du JSON de `resolve`.
- `Screens/` : les composants des trois écrans.

## Qui fait quoi

- `Stock` (dossier parent) garde seulement la réserve (`Count`, `Begin`, `End`, `HasNext`) : l'appel au serveur n'est plus fait à l'ouverture de la révélation.
- La box s'ouvre à l'arrivée sur l'écran `box` ; ses cartons sont posés d'après `opening.cartons`, un par entrée.
- Le bouton « Terminer » de l'écran `fin` est un `StockNext` : il envoie `resolve`, puis ouvre la box suivante de la réserve ou revient à la pièce.

## Pourquoi

- Elle a dit : les écrans de box affichent le tirage du serveur au lieu de maquettes.
