# Save

Sauvegarde de jeu : un fichier local (`save.json`, dans `Application.persistentDataPath`) et le serveur, qui fait foi.

- `SaveData.cs` : le document de jeu (`coins`, `gems`, `level`, `cars`, `items`, `flags`), les classes `SaveCar`, `SaveItem`, `SaveFlag` (une liste de `key`/`value`, JsonUtility ne gère pas les dictionnaires) et `SaveState` (`version`, `hash`, `data`) : la réponse de `GET /save`, gardée telle quelle dans le fichier local.
- `LocalSave.cs` : lecture de `save.json` (absent ou illisible : `null`) et écriture atomique (fichier `.tmp` puis remplacement).
- `SaveSync.cs` : `SyncAtStartup()` au démarrage et `Push(data)` à chaque écriture.

## Qui fait quoi

- `SyncAtStartup()` : expose tout de suite le cache local (`Current`, événement `Changed`) pour charger vite, puis `Refresh()`.
- `Refresh()` : lit `GET /save` et remplace le cache (le serveur fait foi : un `save.json` modifié ou abîmé est corrigé). Hors ligne, le cache reste affiché.
- `Apply(state)` : pour les actions de jeu à venir, qui renverront la sauvegarde modifiée par le serveur. Le jeu n'écrit jamais la sauvegarde lui-même : tirages, récompenses et calculs se font sur le serveur.
- Le hash n'est jamais recalculé côté Unity : celui que renvoie le serveur est gardé tel quel.
- Le jeton de connexion n'est pas dans la sauvegarde (il reste dans `Network/Session.cs`).

## Comment

- Au démarrage : `Project.Save.SaveSync.SyncAtStartup()` (méthode statique `async Awaitable`).
- Pour écrire : `Project.Save.SaveSync.Push(data)`, avec un `SaveData` dont les listes (`cars`, `items`, `flags`) ne sont jamais `null` : le serveur refuse un document incomplet (400 `invalid_save`).

## Pourquoi

- Le serveur fait foi pour que le joueur ne perde pas sa progression d'un appareil à l'autre, et que la sauvegarde locale ne triche pas.
- Le hash est celui du serveur : le JSON canonique (clés triées) est difficile à reproduire à l'identique en C#.
