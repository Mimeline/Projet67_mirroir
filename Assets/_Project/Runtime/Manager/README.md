# Manager

- `SceneManager.cs` : charge et décharge les scènes en additif.
- `SceneNames.cs` : chemins des scènes.
- `GameManager.cs` : gère les niveaux, lance les différentes logiques en fonction du contexte.
- `Boot.cs` : objet indestructible de la scène `Root`, porte les gestionnaires et charge le lobby au démarrage.
- `NetworkManager.cs` : lien avec le serveur du jeu. Ajouté à l'objet `Boot` au démarrage ; cale l'horloge sur le serveur (`ServerNow`), crée l'invité au premier lancement, en recrée un si le serveur l'a purgé, charge la configuration des pubs (`Ads.LoadConfig`), puis la sauvegarde (`SaveSync.SyncAtStartup`), même hors ligne (cache). Adresse du serveur dans le champ `serverUrl`.
