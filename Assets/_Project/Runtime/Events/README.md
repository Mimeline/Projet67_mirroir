# Events

Les events du jeu (le tuto du début en est un) : c'est le serveur qui donne la liste des étapes, les passages d'une étape à l'autre et les scripts de dialogue (`GameSrv`, `GET /events`, définition dans `deploiement/events.json`). Le jeu les applique.

- `EventDefs.cs` : les classes JSON (`EventDef` : `id`, `steps`, `step` courante, `transitions`, `rules`).
- `EventSteps.cs` : `Load()` (lit `GET /events` au démarrage), `Active` (le premier event dont l'étape n'est pas la dernière), `Current` (son étape), `Advance(finished)` (demande au serveur de passer à l'étape suivante, puis applique la sauvegarde qu'il renvoie) et l'événement `Changed`. Il publie l'étape dans `DialogContext` et les règles de l'event dans `DialogRules` : les règles de dialogue ne sont plus dans la scène mais envoyées par le serveur. L'éditeur parle au vrai serveur, avec le compte éditeur remis à zéro à chaque Play.
- `EventTransitions.cs` : les passages d'étape donnés par le serveur : quitter ou rejoindre un lieu (un écran, ou une pièce `room:N`) fait avancer l'event actif. Il suit `ScreenRouter` et `RoomPager` ; le lieu de départ du jeu ne compte pas.

## Pourquoi

- Elle a dit : le serveur fait foi et le jeu n'écrit jamais la sauvegarde ; les scripts du tuto sont envoyés par le serveur, qui donne la liste des étapes : c'est un event.
