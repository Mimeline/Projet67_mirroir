# Screens

Les composants des écrans de box, branchés sur les prefabs `box`, `revelation` et `fin` (`Content/Prefabs/Screens/Box/`).

- `BoxScreen.cs` (écran `box`) : à l'arrivée, vide la rangée, montre la roue, ouvre la box (`OpeningApi.Open`) sauf si un tirage est déjà dans la sauvegarde ou si l'appel est déjà parti (pas de second `/boxes/open` après fermeture et réouverture), attend le Sheet, puis pose un `CartonView` par carton du tirage dans la rangée `row` (les montants sont préfixés de « + »), à partir du modèle `template` (un carton inactif, hors de la rangée). Le bouton `skip` est caché pendant l'attente et rendu à la pose des cartons : un toucher avant la réponse de `/boxes/open` ouvrait la révélation sans tirage.
- `CartonView.cs` : écrit le genre (`item`, `coins`, `gems`, sinon « Lorem ipsum ») et le contenu sur la face du carton, colore l'icône (AAB3C5 item, FFC531 coins, 2FA8FF gems, transparente sinon) et ferme le carton ; le contenu est visible au retournement (`Flip`).
- `RevealScreen.cs` (écran `revelation`) : la voiture tirée (modèle, rareté et état en français par `CarLabels`, état des quatre éléments). Chaque tag prend la couleur de son état, le libellé est en `Palette.OnGold` (lisible sur doré) et la largeur du tag suit le texte (`TagLabel`). Sans voiture tirée, attend que la main (`Hand.Busy`) et les appels suivis (`EventGate.Running`) soient terminés (au plus 30 images), valide l'étape du tuto dont le lieu est `revelation`, puis ouvre `fin`.
- `FinScreen.cs` (écran `fin`) : les gains coins et gems, une ligne par item distinct (à partir de `itemTemplate`), le choix de la voiture (garder ou recycler, `car`), le nom et l'état de la voiture en français (`carName`, `carState`, `CarLabels`) ; au départ la voiture vaut `OpeningChoices.DefaultCar`. L'écran se redessine à chaque sauvegarde reçue (`SaveSync.Changed`), sans réinitialiser les choix. Le panneau de la voiture (`carPanel`) se cache sans voiture, le panneau des items sans item, chaque gain à zéro et les gains s'ils sont tous deux à zéro.
- `FinItemRow.cs` : `Fill` pose une ligne par item distinct ; une ligne d'item, son `Choice` garder ou vendre (ordre dans `OpeningIndex`).

## Pourquoi

- Elle a dit : les écrans de box affichent le tirage du serveur au lieu de maquettes.
- Sans tirage après l'ouverture : `Stock.End()` ; si l'appel a échoué, l'objet `error` s'affiche et le toucher ramène à la pièce, sinon retour direct à la pièce. Un tirage sans carton mais avec voiture compte comme un tirage (`OpeningData.HasDraw`).
