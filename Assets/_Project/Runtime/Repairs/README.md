# Repairs

Les réparations du poste 1 de l'Atelier : confier une voiture, accélérer, voir le minuteur. Il n'y a plus d'écran `reparateur` : l'Atelier est le seul endroit où l'on répare et accélère.

- `Repairs.cs` : `Start(slot, car)` (`POST /repairs/start`), `Speedup(slot)` (`POST /repairs/speedup`), `Load()` (`GET /save`), `Slots` (les réparations en cours, par numéro de poste), `Changed`. Chaque réponse est une sauvegarde complète, appliquée par `SaveSync`.
- `RepairData.cs` : `RepairSlotData` (`car`, `started_ms`, `ends_ms`), les corps des routes, et `RepairSlots.Parse` qui lit la clé `repairs` de la sauvegarde.
- `RepairRaw.cs` : les appels qui gardent la réponse en texte (même jeton, mêmes erreurs `ApiException` qu'`Api`).
- `RepairSlot.cs` : le composant du poste. Libre, il ouvre le choix de la voiture ; occupé, il affiche le temps restant (`ends_ms` moins `NetworkManager.ServerNow`) et ses actions (`withBusy`, le bouton d'accélération `speedup`).
- `RepairPicker.cs` : le choix de la voiture, un bouton par voiture du garage (`Car 0`, `Car 1`…), créé à l'ouverture et rempli dès que la sauvegarde contient des voitures.

Pourquoi : faire de l'Atelier le seul endroit où l'on répare et accélère.
