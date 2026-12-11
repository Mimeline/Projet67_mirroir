# Repairs

Les réparations du poste 1 de l'Atelier : confier une voiture, accélérer, voir le minuteur, récupérer la voiture finie. Il n'y a plus d'écran `reparateur` : l'Atelier est le seul endroit où l'on répare et accélère.

- `Repairs.cs` : `Load()` (`GET /save`), `Slots` (les réparations par numéro de poste, finies comprises tant qu'elles ne sont pas récupérées), `Changed`, `Send` (applique la sauvegarde renvoyée par `SaveSync` et la rend, ou rend `null` si le serveur refuse).
- `RepairCalls.cs` : `Start(slot, car)` (`POST /repairs/start`), `Speedup(slot)` (`POST /repairs/speedup`), `Collect(slot)` (`POST /repairs/collect`), `Check(slot, stillWanted)` (`POST /repairs/check` ; rend `finished` lu dans la réponse, ou `null` quand `stillWanted` devient faux).
- `Json/` : `RepairData.cs` (`RepairSlotData` : `car`, `started_ms`, `duration_ms` ; `RepairCheck` : `finished` ; les corps des routes ; `RepairSlots.Parse` qui lit la clé `repairs` de la sauvegarde) et `RepairRaw.cs` (les appels qui gardent la réponse en texte, mêmes erreurs `ApiException` qu'`Api`).
- `RepairSlot.cs` : le composant du poste. Libre, il ouvre le choix de la voiture. En cours, le restant part de `started_ms + duration_ms` moins `NetworkManager.ServerNow`, puis s'écoule localement ; à zéro, `Check` est réessayé (délai doublé de 2 s à 16 s) jusqu'à une réponse, tant que le poste est actif, avec la roue `Spinner` à la place du minuteur : si `finished` est vrai, le poste propose « Récupérer » ; sinon le restant est recalculé depuis la sauvegarde renvoyée, avec au moins 2 s avant le prochain `Check`, et le décompte repart. Ses actions (`withBusy`, le bouton `speedup`) sont visibles pendant la réparation.
- `RepairCars.cs` : les voitures du garage (sauvegarde) proposées à `ItemSelect`, l'écran de sélection d'item.

## Pourquoi

- Elle a dit : faire de l'Atelier le seul endroit où l'on répare et accélère, et il faut une action pour prendre la voiture, sinon le poste reste « en réparation » pour toujours.
- Décision D8 : la roue de chargement est le widget unique `UI/Loading/Spinner`, posée sous l'objet `Time` du poste dans `Room Atelier.prefab`.
- `RepairRaw` recopie encore l'envoi HTTP d'`Network/Api` : `Api.Send` est privé et `Network/Api.cs` est hors du lot, donc la fusion reste à faire.
