# Network

Appels au serveur du jeu (`GameSrv`, https://gamesrv.selixy.dev), en HTTP et JSON. Le composant qui s'en sert au démarrage est `Manager/NetworkManager.cs`.

- `Api.cs` : `Api.Get<T>`, `Api.Post<T>` (corps sérialisé par `JsonUtility`) et `Api.PostJson<T>` (corps JSON déjà écrit, pour un dictionnaire), avec `Awaitable` et le jeton du joueur ; une erreur lève `ApiException` (`Status`, `Code` renvoyé par le serveur).
- `Session.cs` : jeton et id du joueur, gardés dans les `PlayerPrefs`.
- `Accounts.cs` : `EnsurePlayer` (invité au premier lancement ; dans l'éditeur, le compte éditeur du serveur, `POST /account/editor`, remis à zéro à chaque Play), `Register` (pseudo, mail, mot de passe : l'invité devient un compte), `Login`, `Me` (profil, monnaies, niveau), `Providers` (modes de connexion disponibles : les boutons Google et Apple se grisent tant qu'ils sont à faux).
- `Game.cs` : `Garage`, `Inventory`.
- `Messages.cs` : les classes JSON, aux noms de champs du serveur.

Les routes du serveur sont décrites dans `GameSrv/src/routes/README.md`.
