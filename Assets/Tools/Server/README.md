# Server

Le serveur de jeu utilisé par l'éditeur, choisi dans le menu `Outils > Serveur`.

- `ServerAddress.cs` : l'adresse choisie, gardée par poste (`EditorPrefs`) ; vide, c'est la prod. Elle est donnée à `NetworkManager.TestUrl` au chargement du code et à chaque entrée en mode Play, et annoncée dans la console.
- `ServerMenu.cs` : les entrées du menu : `Prod`, `Adresse locale` (`http://127.0.0.1:3260`), `Autre adresse…` ; celle en cours est cochée.
- `ServerWindow.cs` : la saisie d'une autre adresse.

## Pourquoi

Par défaut, les essais passent par la prod ; au besoin, on met une autre adresse, dont une adresse locale.
