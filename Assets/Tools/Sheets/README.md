# Sheets

Télécharge les onglets du Google Sheet et les écrit en JSON dans `Assets/StreamingAssets/Sheets/`, lus ensuite par `Project.Sheets` (runtime).

- `SheetsConfig.cs` : identifiant du Sheet, onglets (nom et gid), dossier de sortie. Le Sheet doit être partagé en lecture par lien.
- `Csv.cs` : lit le CSV de l'export Google Sheets.
- `SheetsFetch.cs` : télécharge chaque onglet et écrit son JSON ; un onglet qui échoue garde son ancien JSON.
- `SheetsMenu.cs` : menu `Tools/Sheets` (mettre à jour maintenant, mettre à jour à chaque Play).
- `SheetsHooks.cs` : mise à jour automatique avant un build et au lancement du Play.

Pourquoi : les données se modifient dans le Sheet sans toucher au jeu ; le JSON local permet de jouer et de builder sans réseau. Pour ajouter un onglet, l'ajouter dans `SheetsConfig.Tabs`.
