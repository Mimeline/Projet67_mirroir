# Json

Les données des réparations.

- `RepairData.cs` : `RepairSlotData` (`car`, `started_ms`, `duration_ms`), `RepairCheck` (`finished`) et les corps des routes (`RepairStart`, `RepairSpeedup`, aussi utilisé par `collect` et `check`).
- `RepairSlots.cs` : `Parse(json)` lit la clé `repairs` de la sauvegarde.

Pourquoi : `JsonUtility` ne lit pas les clés numériques de `slots` ; `Parse` les repère une à une dans le texte de la sauvegarde gardé dans `SaveState.raw`.
