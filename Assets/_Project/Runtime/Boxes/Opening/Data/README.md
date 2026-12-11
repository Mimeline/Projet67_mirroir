# Data

Ce qui se lit ou se prépare à partir du tirage, sans appel au serveur.

- `OpeningData.cs` : `Current` (`opening` de la sauvegarde), `Cartons`, `HasCar`, `Car`, `Total(kind)` (somme des `coins` ou `gems`), `ItemIds()` (items distincts, dans l'ordre du tirage), `Quantity(id)`.
- `OpeningCatalog.cs` : `Load(done)` (coroutine) charge les onglets `Items` et `Cars` du Sheet ; `ItemName(id)`, `CarName(model)`.
- `OpeningChoices.cs` : les choix de l'écran de fin. `Begin(hasCar)` au départ (la voiture vaut `keep` si elle existe, sinon `null`) ; `SetCar`, `SetItem` ; `CarChanged` prévient l'écran quand le recyclage est imposé.
- `OpeningJson.cs` : écrit le corps de `POST /boxes/resolve` à la main (JsonUtility ne sait pas écrire un dictionnaire).

## Pourquoi

- Elle a dit : les écrans de box affichent le tirage du serveur au lieu de maquettes.
