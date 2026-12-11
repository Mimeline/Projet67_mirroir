# Messages

La messagerie du jeu : la boîte du joueur, sa liste, le détail d'un message et la pastille des non lus.

- `Json/` (`Project.Messages.Json`) : les classes JSON de la messagerie (`MailMessage`, `InboxReply`…), aux noms de champs du serveur.
- `Inbox.cs` : `Messages`, `Selected`, `Unread`, `Changed`, `Refresh()` (lit `GET /messages`) et `Claim(message)` (`POST /messages/claim`, puis la sauvegarde renvoyée remplace le cache ; rend le code d'erreur du serveur, `null` si tout est passé, et le journalise). Dans l'éditeur il n'y a pas de serveur : le cadeau du tuto apparaît à l'étape `gift`, comme le fait le serveur.
- `MessageTexts.cs` : titre et corps d'un message, cherchés dans le Sheet (onglet `Dialogs`, situation `msg_<type>`, variantes `title` et `body`) ; la récompense est composée des montants.
- `Screens/` (`Project.Messages.Screens`) : les trois composants des prefabs, décrits dans son `README.md`.

## Pourquoi

- Elle a dit : le tuto offre un pack de 3 box, il faut donc une messagerie, accessible par le menu du profil. Les textes viennent du Sheet : le jeu n'invente aucune réplique.
