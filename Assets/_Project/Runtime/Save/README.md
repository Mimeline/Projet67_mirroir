# Save

Sauvegarde de jeu : un fichier local (`save.json`, dans `Application.persistentDataPath`) et le serveur, qui fait foi.

- `SaveData.cs` : le document de jeu (`coins`, `gems`, `level`, `cars`, `items`, `flags`), les classes `SaveCar`, `SaveItem`, `SaveFlag` (une liste de `key`/`value`, JsonUtility ne gère pas les dictionnaires) et `SaveFile` (`version`, `hash`, `pending`, `data`) du fichier local.
- `SaveMessages.cs` : `SaveReply` (réponse de `GET /save` et de `POST /save`) et `SaveRequest` (`base_version`, `data`).
- `LocalSave.cs` : lecture de `save.json` (absent ou illisible : `null`) et écriture atomique (fichier `.tmp` puis remplacement).
- `SaveSync.cs` : `SyncAtStartup()` au démarrage et `Push(data)` à chaque écriture.

## Qui fait quoi

- `SyncAtStartup()` : lit `GET /save`. Si le fichier local est absent, ou si sa version ou son hash diffèrent de ceux du serveur, il est remplacé par la sauvegarde du serveur. Si le local est `pending` (écriture hors ligne) et que sa version de base est celle du serveur, il pousse d'abord ce local.
- `Push(data)` : écrit le local en `pending`, puis `POST /save` avec la version locale. Si le serveur répond en conflit (409), `SyncAtStartup()` : le serveur gagne. Hors ligne, le local reste `pending` jusqu'au prochain démarrage.
- Le hash n'est jamais recalculé côté Unity : celui que renvoie le serveur est gardé tel quel et comparé à celui du fichier.
- Le jeton de connexion n'est pas dans la sauvegarde (il reste dans `Network/Session.cs`).

## Comment

- Au démarrage : `Project.Save.SaveSync.SyncAtStartup()` (méthode statique `async Awaitable`).
- Pour écrire : `Project.Save.SaveSync.Push(data)`, avec un `SaveData` dont les listes (`cars`, `items`, `flags`) ne sont jamais `null` : le serveur refuse un document incomplet (400 `invalid_save`).

## Pourquoi

- Le serveur fait foi pour que le joueur ne perde pas sa progression d'un appareil à l'autre, et que la sauvegarde locale ne triche pas.
- Le hash est celui du serveur : le JSON canonique (clés triées) est difficile à reproduire à l'identique en C#.
