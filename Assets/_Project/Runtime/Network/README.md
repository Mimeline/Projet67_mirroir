# Network

Appels au serveur du jeu (`GameSrv`, https://gamesrv.selixy.dev), en HTTP et JSON. Le composant qui s'en sert au démarrage est `Manager/NetworkManager.cs`.

- `Api.cs` : `Api.Get<T>`, `Api.Post<T>` (corps sérialisé par `JsonUtility`) et `Api.PostJson<T>` (corps JSON déjà écrit, pour un dictionnaire), avec `Awaitable` et le jeton du joueur ; `Api.Text` rend le texte brut de la réponse. Chaque requête a un délai de 10 s. `Api.BaseUrl` n'a pas de valeur par défaut : `NetworkManager` la pose depuis son champ `serverUrl`, seule définition de l'adresse.
- `ApiException.cs` : toute erreur (réponse en erreur, délai dépassé, réponse non JSON) lève `ApiException` (`Status`, 0 sans réponse exploitable ; `Code` renvoyé par le serveur, ou `invalid_response`).
- `Session.cs` : jeton et id du joueur, gardés dans les `PlayerPrefs`.
- `Accounts.cs` : `EnsurePlayer` (invité au premier lancement ; dans l'éditeur, le compte éditeur du serveur, `POST /account/editor`, remis à zéro à chaque Play), `Register` (pseudo, mail, mot de passe : l'invité devient un compte), `Login`, `Me` (profil, monnaies, niveau), `Providers` (modes de connexion disponibles). `Register`, `Login` et `Providers` ne sont appelés par aucun écran : l'écran Compte n'a pas d'action.
- `NetworkJson.cs` : les classes JSON du compte et de l'horloge, aux noms de champs du serveur (celles des pubs : `Ads/Json/AdsJson.cs`).

Les routes du serveur sont décrites dans `GameSrv/src/routes/README.md`.
