# Sheets

Lit les données du Google Sheet, téléchargées en JSON par l'outil `Tools/Sheets`.

- `SheetData.cs` : format JSON d'un onglet (nom, colonnes, lignes de cellules).
- `SheetTable.cs` : un onglet chargé, cellules lues par numéro de ligne et nom de colonne.
- `SheetStore.cs` : charge les JSON de `StreamingAssets/Sheets/` (coroutine, valable sur mobile et en WebGL) et les garde en mémoire.
- `Dialogs.cs` : onglet `Dialogs`, une ligne par réplique, repérée par `situation` + `variant` ; `Find(situation, variante)` et `Variants(situation)`.
- `Portraits.cs` : onglets `Poses` et `Expressions`, qui donnent le sprite d'un personnage (chemin sous `Resources/Characters/`).

Pourquoi : un seul Sheet sert plusieurs situations du jeu ; chaque nouvel onglet se lit avec `SheetStore` et un accès typé comme `Dialogs`.
