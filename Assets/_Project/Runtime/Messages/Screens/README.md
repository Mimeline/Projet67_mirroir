# Screens

Les composants des écrans de la messagerie, branchés sur les prefabs `messagerie`, `message` et le menu du profil (`Content/Prefabs/Screens/Messages/`).

- `MessageList.cs` : sur l'écran `messagerie`, une ligne par message copiée du modèle (le texte `Empty` quand la boîte est vide) ; toucher une ligne ouvre l'écran `message`.
- `MessageDetail.cs` : sur l'écran `message`, expéditeur, texte et récompense ; la récompense se récupère à l'ouverture du message (le bouton reste pour un message déjà ouvert sans récupération). Si `Inbox.Claim` rend un code d'erreur, le bouton redevient actif, l'objet `Erreur` (« Lorem ipsum ») s'affiche et `Stock.Begin()` n'est pas appelé ; sinon les box ouvrent l'écran des cartons.
- `InboxBadge.cs` : pastille du nombre de messages non récupérés (sur le profil et sur la ligne Messagerie du menu).

## Pourquoi

- Décision de la nuit, à valider par Selixy : un message d'erreur visible réutilise « Lorem ipsum » dans un objet d'erreur unique par écran ; le code serveur est journalisé par `Inbox`.
