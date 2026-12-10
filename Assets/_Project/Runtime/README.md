# Runtime

- `Manager/` : gestionnaires des scènes et du jeu, démarrage.
- `Performance/` : réglages de performance au démarrage.
- `Network/` : appels au serveur du jeu (HTTP, JSON), session du joueur.
- `Save/` : sauvegarde de jeu, fichier local et synchronisation avec le serveur.
- `Ads/` : pubs (interstitielles, récompensées, annonces maison), fournisseur remplaçable.
- `Sheets/` : données du Google Sheet (dialogues, poses, expressions), reçues du serveur (`GET /sheets`), qui lit le Sheet.
- `UI/` : maquette « dépôt en coupe » (pièces, navigation, bulle de dialogue).
- `Events/` : les events du serveur (le tuto du début) : une étape = un lieu, une réplique, une action.
- `Boxes/` : la réserve de box (le cadeau du tuto) et leur ouverture une à une.
- `Messages/` : la messagerie (boîte du joueur, liste, détail, pastille), accessible par le menu du profil.
- `Repairs/` : les réparations du poste 1 de l'Atelier (départ, accélération, minuteur lié à la sauvegarde).
