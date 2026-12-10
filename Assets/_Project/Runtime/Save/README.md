# Save

Sauvegarde de jeu : un fichier local (`save.json`, dans `Application.persistentDataPath`) et le serveur, qui fait foi.

- `SaveData.cs` : le document de jeu (`coins`, `gems`, `level`, `boxes`, `cars`, `items`, `flags`), les classes `SaveCar`, `SaveItem`, `SaveFlag` (une liste de `key`/`value`, JsonUtility ne gère pas les dictionnaires) et `SaveState` (`version`, `hash`, `data`) : la réponse de `GET /save`, gardée telle quelle dans le fichier local.
- `LocalSave.cs` : lecture de `save.json` (absent ou illisible : `null`), écriture atomique (fichier `.tmp` puis remplacement).
- `SaveSync.cs` (dans l'éditeur, le cache local est ignoré : le compte éditeur repart de zéro) : `SyncAtStartup()`, `Refresh()`, `Apply(state)`, `Current`, `Changed`.

## Qui fait quoi

- `SyncAtStartup()` : expose tout de suite le cache local (`Current`, événement `Changed`) pour charger vite, puis `Refresh()`.
- `Refresh()` : lit `GET /save` et remplace le cache (le serveur fait foi : un `save.json` modifié ou abîmé est corrigé). Hors ligne, le cache reste affiché.
- `Apply(state)` : pour les actions de jeu à venir, qui renverront la sauvegarde modifiée par le serveur. Le jeu n'écrit jamais la sauvegarde lui-même : tirages, récompenses et calculs se font sur le serveur.
- Le hash n'est jamais recalculé côté Unity : celui que renvoie le serveur est gardé tel quel.
- Le jeton de connexion n'est pas dans la sauvegarde (il reste dans `Network/Session.cs`).

## Comment

- Au démarrage : `Project.Save.SaveSync.SyncAtStartup()` (méthode statique `async Awaitable`).
- Pour suivre les changements : s'abonner à `SaveSync.Changed`.

## Pourquoi

- Elle a dit : « le serveur devra valider les actions, c'est le serveur qui fait les calculs de random des loots, etc. ; le JSON local sert surtout de mémoire tampon pour charger plus vite ».
