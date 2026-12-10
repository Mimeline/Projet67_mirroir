# Events

Les events du jeu (le tuto du début en est un) : c'est le serveur qui donne les étapes, dans l'ordre (`GameSrv`, `GET /events`, lues dans l'onglet `Events` du Google Sheet). Une étape = un lieu, une réplique, une action (la main) et la place de la bulle ; le jeu les applique.

- `EventDefs.cs` : les classes JSON (`EventDef` : `id`, `steps`, `step` courante ; `EventStep` : `place`, `line`, `hand`, `each`, bulle, avatars, `force`).
- `EventSteps.cs` : `Load()` (lit `GET /events` au démarrage), `Active` (le premier event non fini), `Step` (son étape courante), `Advance(finished)` (demande au serveur de passer à l'étape suivante, puis applique la sauvegarde qu'il renvoie) et l'événement `Changed`. Il publie la règle de l'étape courante dans `DialogRules` et son nom dans `DialogContext`. Une étape avec une main se valide quand la main a fini ses cibles (interaction forcée : seule entrée acceptée).
- `EventTap.cs` : une étape sans main se valide d'un tap sur l'écran, au lieu de l'étape.

L'éditeur parle au vrai serveur, avec le compte éditeur remis à zéro à chaque Play.

## Pourquoi

- Elle a dit : le serveur fait foi et le jeu n'écrit jamais la sauvegarde ; c'est le serveur qui donne les étapes d'un event ; une étape se valide quand l'action est faite, ou par un tap sans main.
