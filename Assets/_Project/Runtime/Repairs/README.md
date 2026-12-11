# Repairs

Les réparations de l'Atelier : confier une voiture, accélérer, voir le minuteur, récupérer la voiture finie. Il n'y a plus d'écran `reparateur` : l'Atelier est le seul endroit où l'on répare et accélère.

- `Repairs.cs` : `Slots` (les réparations par numéro de poste, finies comprises tant qu'elles ne sont pas récupérées) et `Changed`. Les postes sont relus dans `state.raw` à chaque sauvegarde reçue du serveur par `SaveCalls` ou `SaveSync.Refresh`, d'où qu'elle vienne.
- `RepairCalls.cs` : `Start(slot, car)`, `Speedup(slot)`, `Collect(slot)` (via `SaveCalls`, qui rend l'erreur du serveur ou `null`) et `Check(slot, stillWanted)` (`POST /repairs/check`). `Check` relance sur une absence de réponse ou un 5xx (délai doublé de 2 s à 16 s), s'arrête sur un 4xx après avoir relu la sauvegarde (`slot_empty` libère le poste), et recale l'horloge (`ClockSync`) quand la réparation n'est pas finie.
- `RepairCars.cs` : les voitures du garage (sauvegarde) proposées à `ItemSelect`, l'écran de sélection d'item.
- `Json/` : les données lues et envoyées, voir son README.
- `Slot/` : le composant du poste et ses deux aides, voir son README.

## Pourquoi

- Elle a dit : faire de l'Atelier le seul endroit où l'on répare et accélère, et il faut une action pour prendre la voiture, sinon le poste reste « en réparation » pour toujours.
- Décision D8 : la roue de chargement est le widget unique `UI/Loading/Spinner`.
- Décision D16 : un échec s'affiche par un objet d'erreur au texte « Lorem ipsum » ; le code reçu du serveur est journalisé par `SaveCalls`.
