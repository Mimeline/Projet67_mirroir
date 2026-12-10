# Messages

La messagerie du jeu : la boîte du joueur, sa liste, le détail d'un message et la pastille des non lus.

- `Json/` : les classes JSON de la messagerie (`MailMessage`, `InboxReply`…), aux noms de champs du serveur.
- `Inbox.cs` : `Messages`, `Selected`, `Unread`, `Changed`, `Refresh()` (lit `GET /messages`) et `Claim(message)` (`POST /messages/claim`, puis la sauvegarde renvoyée remplace le cache). Dans l'éditeur il n'y a pas de serveur : le cadeau du tuto apparaît à l'étape `gift`, comme le fait le serveur.
- `MessageTexts.cs` : titre et corps d'un message, cherchés dans le Sheet (onglet `Dialogs`, situation `msg_<type>`, variantes `title` et `body`) ; la récompense est composée des montants.
- `MessageList.cs` : sur l'écran `messagerie`, une ligne par message copiée du modèle (le texte `Empty` quand la boîte est vide) ; toucher une ligne ouvre l'écran `message`.
- `MessageDetail.cs` : sur l'écran `message`, expéditeur, texte et récompense ; la récompense se récupère à l'ouverture du message (le bouton reste pour un message déjà ouvert sans récupération) et les box ouvrent l'écran des cartons.
- `InboxBadge.cs` : pastille du nombre de messages non récupérés (sur le profil et sur la ligne Messagerie du menu).

## Pourquoi

- Elle a dit : le tuto offre un pack de 3 box, il faut donc une messagerie, accessible par le menu du profil. Les textes viennent du Sheet : le jeu n'invente aucune réplique.
