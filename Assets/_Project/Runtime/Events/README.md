# Events

Les events du jeu (le tuto du début en est un) : c'est le serveur qui donne les étapes, dans l'ordre (`GameSrv`, `GET /events`, lues dans l'onglet `Events` du Google Sheet). Une étape = un lieu, une réplique, une action (la main) ; le jeu les applique et déduit lui-même la bulle, son côté et les avatars (`DialogAuto`, module des dialogues).

- `Steps/` : l'état et le parcours des étapes (namespace `Project.Events.Steps`).
  - `EventDefs.cs` : les classes JSON (`EventDef` : `id`, `steps`, `step` courante ; `EventStep` : `step`, `next`, `place`, `line`, `hand`, `force`).
  - `EventSteps.cs` : `Load()` (lit `GET /events` au démarrage), `Current` (le nom de l'étape courante), `Step` (son étape courante), `Advance(finished)` (passe aussitôt à l'étape suivante dans le jeu, sans attendre le serveur, puis publie `Advanced` que `EventSync` envoie au serveur), `Settle` et l'événement `Changed`.
  - `EventCursor.cs` : l'event actif (`Active`, le premier non fini), l'étape qui suit (`Following`) et la validation, quand la main a fini ses cibles, de l'étape qui la portait (`EventPublish.HandStep`, lue avant le changement d'étape) : `Advance` ignore le nom si l'étape a déjà changé (interaction forcée : seule entrée acceptée).
  - `EventPublish.cs` : publie la règle de l'étape courante dans `DialogRules` et son nom dans `DialogContext` ; retient dans `HandStep` le nom de l'étape qui porte la main ; remet les events à zéro à chaque démarrage.
- `EventSync.cs` : `Drained()` attend que la file soit vidée (utilisé avant `POST /boxes/open`) ; file d'envoi des étapes au serveur (`POST /events/advance`), dans l'ordre et en arrière-plan ; applique la sauvegarde de chaque réponse ; l'envoi est protégé par `try/finally` (la file ne reste jamais bloquée) ; si le serveur refuse une étape, les events sont rechargés depuis lui.
- `EventTap.cs` : une étape sans main se valide d'un tap sur l'écran, au lieu de l'étape.

L'éditeur parle au vrai serveur, avec le compte éditeur remis à zéro à chaque Play.

## Pourquoi

- Elle a dit : tout l'event se charge d'un coup au démarrage et le joueur n'attend jamais le serveur d'une étape à l'autre (la latence était horrible) ; le serveur reste la référence et reçoit les étapes en arrière-plan.
- Elle a dit : le serveur fait foi et le jeu n'écrit jamais la sauvegarde ; c'est le serveur qui donne les étapes d'un event ; une étape se valide quand l'action est faite, ou par un tap sans main.
