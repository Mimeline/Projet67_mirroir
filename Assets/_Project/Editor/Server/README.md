# Server

L'adresse du serveur de jeu utilisée par l'éditeur.

- `ServerAddress.cs` : au chargement du code et à chaque entrée en mode Play, lit `SERVER_URL` dans `.tools/config.env` et la donne à `NetworkManager.TestUrl`. Vide : le jeu garde l'adresse de la prod. Une adresse d'essai est annoncée dans la console.

## Pourquoi

Par défaut, les essais passent par la prod ; au besoin, on met une autre adresse dans `.tools`, dont une adresse locale.
