# Runtime

- `Project.Runtime.asmdef` : l'assembly du jeu.
- `Manager/` : gestionnaires des scènes et du jeu, démarrage.
- `Performance/` : réglages de performance au démarrage.
- `Network/` : appels au serveur du jeu (HTTP, JSON), session du joueur.
- `Common/` : code partagé (`Actions/`, `Clock/`, `Colors/`).
- `Save/` : sauvegarde de jeu, fichier local et synchronisation avec le serveur.
- `Ads/` : pubs (interstitielles, récompensées, annonces maison), fournisseur remplaçable.
- `Sheets/` : données du Google Sheet (dialogues, poses, expressions), reçues du serveur (`GET /sheets`), qui lit le Sheet.
- `UI/` : maquette « dépôt en coupe » (pièces, navigation, bulle de dialogue).
- `Events/` : les events du serveur (le tuto du début) : une étape = un lieu, une réplique, une action.
- `Boxes/` : la réserve de box (le cadeau du tuto) et leur ouverture une à une.
- `Sales/` : la vente d'une voiture (mise en vente au prix choisi, offre d'un acheteur dans la pièce Vente, acceptation) ; `Sales.cs` parle aux routes `/sales/*`.
- `Messages/` : la messagerie (boîte du joueur, liste, détail, pastille), accessible par le menu du profil.
- `Repairs/` : les réparations du poste 1 de l'Atelier (départ, accélération, minuteur lié à la sauvegarde).
- `Offline/` : l'objet « hors ligne » de la scène `UI`, affiché tant que la connexion ou `/sheets` n'a pas abouti.
- `Garage/` : la pièce garage, lue dans la sauvegarde.
- `Inventory/` : l'écran `inventaire`, la collection d'items (catalogue du Sheet croisé avec la sauvegarde) et son compteur x/y collectés.
