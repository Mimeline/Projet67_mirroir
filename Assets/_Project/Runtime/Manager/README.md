# Manager

- `SceneManager.cs` : charge les scènes en additif.
- `SceneNames.cs` : chemins des scènes.
- `GameManager.cs` : composant de l'objet `Boot`, classe vide.
- `Boot.cs` : objet indestructible de la scène `Root`, porte les gestionnaires et charge le lobby au démarrage.
- `NetworkManager.cs` : lien avec le serveur du jeu. Ajouté à l'objet `Boot` au démarrage ; cale l'horloge sur le serveur (`ClockSync`, lue par `Common/Clock/ServerClock`), crée l'invité au premier lancement, en recrée un si le serveur l'a purgé, lit la sauvegarde (`SaveSync.SyncAtStartup`) dès que le joueur est établi, puis charge la configuration des pubs (`Ads.LoadConfig`) et les étapes d'events. Chaque étape qui échoue est réessayée en arrière-plan (2 s, doublé jusqu'à 30 s) sans bloquer les suivantes ; `Connected` passe à vrai quand le joueur est établi. L'adresse du serveur est la valeur par défaut du champ `serverUrl`, posée dans `Api.BaseUrl` ; dans l'éditeur, `TestUrl` la remplace quand une adresse d'essai est choisie (`Outils > Serveur`, `Assets/Tools/Server`).
