# Manager

- `SceneManager.cs` : charge et décharge les scènes en additif.
- `SceneNames.cs` : chemins des scènes.
- `GameManager.cs` : gère les niveaux, lance les différentes logiques en fonction du contexte.
- `Boot.cs` : objet indestructible de la scène `Root`, porte les gestionnaires et charge le lobby au démarrage.
- `NetworkManager.cs` : lien avec le serveur du jeu. Ajouté à l'objet `Boot` au démarrage ; cale l'horloge sur le serveur (`ClockSync`, lue par `ServerNow` ou `Common/Clock/ServerClock`), crée l'invité au premier lancement, en recrée un si le serveur l'a purgé, charge la configuration des pubs (`Ads.LoadConfig`) et les étapes d'events, puis la sauvegarde (`SaveSync.SyncAtStartup`), même hors ligne (cache). Chaque étape qui échoue est réessayée en arrière-plan (2 s, doublé jusqu'à 30 s) sans bloquer les suivantes ; `Connected` passe à vrai quand le joueur est établi. Adresse du serveur dans le champ `serverUrl`.
