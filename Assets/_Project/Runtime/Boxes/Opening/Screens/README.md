# Screens

Les composants des écrans de box, branchés sur les prefabs `box`, `revelation` et `fin` (`Content/Prefabs/Screens/Box/`).

- `BoxScreen.cs` (écran `box`) : à l'arrivée, vide la rangée, montre la roue, ouvre la box (`OpeningApi.Open`) sauf si un tirage est déjà dans la sauvegarde ou si l'appel est déjà parti (pas de second `/boxes/open` après fermeture et réouverture), attend le Sheet, puis pose un `CartonView` par carton du tirage dans la rangée `row`, à partir du modèle `template` (un carton inactif, hors de la rangée).
- `CartonView.cs` : écrit le contenu sur la face du carton et le ferme ; le contenu est visible au retournement (`Flip`).
- `RevealScreen.cs` (écran `revelation`) : la voiture tirée (modèle, rareté, état, état des quatre éléments). Sans voiture tirée, ouvre `fin` à l'image suivante.
- `FinScreen.cs` (écran `fin`) : les gains coins et gems, une ligne par item distinct (à partir de `itemTemplate`), le choix de la voiture (garder ou recycler, `car`), le nom et l'état de la voiture (`carName`, `carState`). Le panneau de la voiture (`carPanel`) se cache sans voiture.
- `FinItemRow.cs` : une ligne d'item, son `Choice` garder (0) ou vendre (1).

## Pourquoi

- Elle a dit : les écrans de box affichent le tirage du serveur au lieu de maquettes.
- Sans tirage après l'ouverture (échec), l'écran `box` rend la main : `Stock.End()` puis retour à la pièce.
