# Tuto

Le tuto du début, côté jeu : l'étape courante. Chaque étape est publiée dans le contexte du dialogue (`DialogContext`), dont les règles choisissent la réplique.

- `TutoSteps.cs` : les étapes (`scrap_box`, `repair_box`, `repair_garage`, `repair_speedup`, `sale`, `gift`, `done`), `Current` (lue dans le drapeau `tuto_step` de la sauvegarde ; absent : `scrap_box`) et `Advance(finished)` (demande au serveur de passer à l'étape suivante, puis applique la sauvegarde qu'il renvoie). L'éditeur parle au vrai serveur, comme le jeu installé, avec l'invité gardé dans les `PlayerPrefs` (événement `Changed`).
- `TutoReply.cs` : les classes JSON de `POST /tuto/advance`.
- `TutoTransitions.cs` : les passages d'étape : quitter ou rejoindre un lieu (un écran, ou une pièce `room:N`) fait avancer l'étape courante (`fin` quitté, `reparateur` rejoint puis quitté, `room:2` rejoint ; à l'étape `gift`, `fin` quitté vers `room:2`, donc quand la réserve de box est vide). Il suit `ScreenRouter` et `RoomPager` ; le lieu de départ du jeu ne compte pas.

## Pourquoi

- Elle a dit : le serveur fait foi, le jeu n'écrit jamais la sauvegarde. Le jeu demande, le serveur avance l'étape (`GameSrv`, `POST /tuto/advance`).
