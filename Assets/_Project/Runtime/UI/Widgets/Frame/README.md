# Frame

- `SaveLabel.cs` : écrit un nombre de la sauvegarde dans le `Text` du même objet (pièces et gems de la `TopBar`, niveau, statistiques du `profil`), à chaque `SaveSync.Changed`. `prefix` garde le mot déjà affiché (« Niv. »).
- `SaveFields.cs` : la liste des nombres lisibles (`SaveField`) et leur lecture dans la sauvegarde.
- `PseudoLabel.cs` : écrit le pseudo reçu de `Accounts.Me()` (le pseudo n'est pas dans la sauvegarde) ; « Lorem ipsum » tant qu'il n'est pas reçu.

## Pourquoi

- Plan de la passe 2, I-C3 : le joueur voyait des valeurs figées. Ce que le serveur ne donne pas (barre d'expérience) est masqué plutôt qu'inventé.
