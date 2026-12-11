# Save

Sauvegarde de jeu : un fichier local (`save.json`, dans `Application.persistentDataPath`) et le serveur, qui fait foi.

- `SaveData.cs` : le document de jeu (`coins`, `gems`, `level`, `boxes`, `cars`, `items`, `seen`, `opening`, `stats`, `flags`, `sales`), ses classes (`SaveCar`, `SaveItem`, `SaveSeen`, `SaveStats`, `SaveCarton`, `SaveDrawnCar`, `SaveOpening`, `SaveFlag`…), `SaveState` (`version`, `hash`, `data`, et `raw`, le texte reçu du serveur, jamais écrit) et `SaveEnvelopeReply` (la clé `save` des réponses enveloppées).
- `LocalSave.cs` : lecture de `save.json` (absent ou illisible : `null`), écriture atomique (fichier `.tmp` puis remplacement) ; une écriture impossible (`IOException`, `UnauthorizedAccessException`) est journalisée, le cache n'est pas indispensable.
- `SaveSync.cs` (dans l'éditeur, le cache local est ignoré : le compte éditeur repart de zéro) : `SyncAtStartup()`, `Refresh()`, `Apply(state)`, `ApplyText(json)`, `Current`, `Changed`.
- `SaveCalls.cs` : le motif « poster, appliquer, journaliser » en un seul endroit. `Post` et `PostJson` rendent l'`ApiException` (`null` si tout est passé) ; `Code(error)` rend le code du serveur. Rien ne lève.
- `SaveEnvelope.cs` : le même motif pour les réponses `{…, save}` (messages, pubs, events) ; rend `SaveReply<T>` (`Error`, `Value`).

## Qui fait quoi

- `SyncAtStartup()` : expose tout de suite le cache local (`Current`, événement `Changed`) pour charger vite, puis `Refresh()`.
- `Refresh()` : lit `GET /save` et remplace le cache (le serveur fait foi : un `save.json` modifié ou abîmé est corrigé). Hors ligne, le cache reste affiché.
- `Apply(state)` : applique la sauvegarde renvoyée par le serveur, sauf si sa `version` est plus ancienne que la dernière reçue (réponses arrivées dans le désordre) ; une exception d'un abonné de `Changed` est journalisée et n'arrête ni les autres abonnés ni l'appel ; `ApplyText(json)` fait de même depuis le texte et le garde dans `raw` (les modules qui lisent une clé que `JsonUtility` ne sait pas lire, comme `Repairs`, la relisent depuis `raw` à chaque `Changed`). Le jeu n'écrit jamais la sauvegarde lui-même : tirages, récompenses et calculs se font sur le serveur.
- Le hash n'est jamais recalculé côté Unity : celui que renvoie le serveur est gardé tel quel.
- Le jeton de connexion n'est pas dans la sauvegarde (il reste dans `Network/Session.cs`).

## Comment

- Au démarrage : `Project.Save.SaveSync.SyncAtStartup()` (méthode statique `async Awaitable`).
- Pour suivre les changements : s'abonner à `SaveSync.Changed`.

## Pourquoi

- Elle a dit : « le serveur devra valider les actions, c'est le serveur qui fait les calculs de random des loots, etc. ; le JSON local sert surtout de mémoire tampon pour charger plus vite ».
