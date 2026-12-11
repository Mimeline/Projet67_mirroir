# Repairs

Les réparations de l'Atelier : confier une voiture, accélérer, voir le minuteur, récupérer la voiture finie. L'Atelier est le seul endroit où l'on répare et accélère.

- `Repairs.cs` : `Slots` (les réparations par numéro de poste, finies comprises tant qu'elles ne sont pas récupérées) et `Changed`. Les postes sont relus dans `state.raw` à chaque sauvegarde reçue du serveur par `SaveCalls` ou `SaveSync.Refresh`, d'où qu'elle vienne.
- `RepairCalls.cs` : `Start(slot, car)`, `Speedup(slot)`, `Collect(slot)` (via `SaveCalls`, qui rend l'erreur du serveur ou `null`) et `Check(slot, stillWanted)` (`POST /repairs/check`). `Check` lit `finished` dans la réponse du serveur (pas dans `SaveSync.Current`) ; il relance sur une absence de réponse ou un 5xx (délai doublé de 2 s à 16 s), s'arrête sur un 4xx après avoir relu la sauvegarde (`slot_empty` libère le poste), et recale l'horloge (`ClockSync`) quand la réparation n'est pas finie.
- `RepairCars.cs` : les voitures du garage (sauvegarde) proposées à `ItemSelect`, l'écran de sélection d'item, avec leur nom de l'onglet `Cars` (« Lorem ipsum » sans nom).
- `Json/` : les données lues et envoyées (`Project.Repairs.Json`), voir son README.
- `Slot/` : le composant du poste et ses deux aides (`Project.Repairs.Slot`), voir son README.

## Pourquoi

- Elle a dit : faire de l'Atelier le seul endroit où l'on répare et accélère, et il faut une action pour prendre la voiture, sinon le poste reste « en réparation » pour toujours.
