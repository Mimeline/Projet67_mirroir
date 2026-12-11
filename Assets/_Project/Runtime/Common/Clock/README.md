# Clock

Horloge du serveur, qui fait foi pour le temps réel (minuteurs de réparation).

- `ServerClock.cs` : `OffsetMs` (décalage appareil-serveur) et `Now` (heure du serveur en UTC). Sans synchronisation, le décalage est nul : `Now` est l'heure de l'appareil.
- `ClockSync.cs` : `Run()` interroge `GET /time` et règle `OffsetMs` au milieu de l'aller-retour. Appelé par `Manager/NetworkManager.cs` au démarrage, réessayé tant qu'il échoue.

Le décalage vit ici, et non dans `Manager`, pour que le jeu (`Repairs`) lise l'heure sans dépendre du démarrage.
