# Data

Ce qui se lit ou se prépare à partir du tirage, sans appel au serveur.

- `OpeningData.cs` : `Current` (`opening` de la sauvegarde), `Cartons`, `HasCar`, `HasDraw` (au moins un carton ou une voiture : un tirage sans carton mais avec voiture existe), `Car`.
- `OpeningCounts.cs` : `Total(kind)` (somme des `coins` ou `gems`), `ItemIds()` (items distincts, dans l'ordre du tirage), `Quantity(id)`.
- `OpeningIndex.cs` : l'ordre des deux choix d'une pastille (`Keep` = 0, `Other` = 1) et sa traduction en choix envoyé au serveur.
- `OpeningCatalog.cs` : `Load(done)` (coroutine) charge les onglets `Items` et `Cars` du Sheet ; `ItemName(id)`, `CarName(model)`.
- `OpeningChoices.cs` : les choix de l'écran de fin. `Begin(voiture)` au départ (la voiture vaut `DefaultCar(état)` : `recycle` si l'état est `wreck`, `keep` sinon ; `null` sans voiture) ; `SetCar`, `SetItem` ; `CarChanged` prévient l'écran quand le recyclage est imposé.

## Pourquoi

- Elle a dit : les écrans de box affichent le tirage du serveur au lieu de maquettes.
- D33 (décision de la nuit, à valider par Selixy) : choix par défaut `recycle` sur une épave, pour ne pas garder l'épave du tuto par mégarde.
