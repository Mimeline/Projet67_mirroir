# Sheets

Les données du Google Sheet, reçues du serveur : c'est lui qui lit le Sheet (`GameSrv`, `GET /sheets`), le jeu ne l'atteint jamais.

- `SheetData.cs` : format JSON d'un onglet (nom, colonnes, lignes de cellules).
- `SheetTable.cs` : un onglet chargé, cellules lues par numéro de ligne et nom de colonne.
- `SheetStore.cs` : `Load(onglets)` (coroutine) demande les onglets au serveur et les garde en mémoire, vidée à chaque lancement : les textes sont donc revérifiés à chaque Play. Des appels simultanés partagent une seule requête. `Failed` est vrai quand la dernière requête a échoué ; `Common/Offline/OfflineNotice` l'affiche.
- `Dialogs.cs` : onglet `Dialogs`, une ligne par réplique, repérée par `situation` + `variant` ; `Find(situation, variante)`.
- `Portraits.cs` : onglets `Poses` et `Expressions`, qui donnent le sprite d'un personnage (chemin sous `Resources/Characters/`, dossier absent aujourd'hui : aucun sprite n'est trouvé).

Pourquoi : un seul Sheet sert plusieurs situations du jeu ; chaque nouvel onglet se lit avec `SheetStore` et un accès typé comme `Dialogs`.
