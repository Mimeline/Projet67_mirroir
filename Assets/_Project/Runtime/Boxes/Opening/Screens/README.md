# Screens

Les composants des écrans de box, branchés sur les prefabs `box`, `revelation` et `fin` (`Content/Prefabs/Screens/Box/`).

- `BoxScreen.cs` (écran `box`) : à l'arrivée, ouvre la box (`OpeningApi.Open`), attend le Sheet, puis pose un `CartonView` par carton du tirage dans la rangée `row`, à partir du modèle `template` (un carton inactif, hors de la rangée).
- `CartonView.cs` : écrit le contenu sur la face du carton et le ferme ; le contenu est visible au retournement (`Flip`).
- `RevealScreen.cs` (écran `revelation`) : la voiture tirée (modèle, rareté, état, état des quatre éléments). Rien si aucune voiture.
- `FinScreen.cs` (écran `fin`) : les gains coins et gems, une ligne par item distinct (à partir de `itemTemplate`), le choix de la voiture (garder ou recycler, `car`). Le panneau de la voiture (`carPanel`) se cache sans voiture.
- `FinItemRow.cs` : une ligne d'item, son `Choice` garder (0) ou vendre (1).

## Pourquoi

- Elle a dit : les écrans de box affichent le tirage du serveur au lieu de maquettes.
