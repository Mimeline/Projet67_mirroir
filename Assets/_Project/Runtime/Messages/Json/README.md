# Json

`MailMessages.cs` : les messages JSON de la messagerie, aux noms de champs du serveur (`GameSrv`, routes `/messages` et `/messages/claim`) : `MailReward`, `MailMessage`, `InboxReply`, `MailClaim`, `MailClaimReply`.

## Pourquoi

- Elle a dit : une limite de 5 éléments par dossier de module ; ces classes ne tiennent donc ni dans `Network/` ni dans `Messages/`.
