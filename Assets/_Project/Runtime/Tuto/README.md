# Tuto

Le tuto du début, côté jeu : l'étape courante. Chaque étape est publiée dans le contexte du dialogue (`DialogContext`), dont les règles choisissent la réplique.

- `TutoSteps.cs` : les étapes (`repair_box`, `repair_garage`, `repair_speedup`, `sale`, `scrap_box`, `gift`, `done`), `Current` (lue dans le drapeau `tuto_step` de la sauvegarde ; absent : `repair_box`) et `Advance(finished)` (demande au serveur de passer à l'étape suivante, puis applique la sauvegarde qu'il renvoie). Dans l'éditeur, pas de sauvegarde ni de serveur : l'étape vit en mémoire et repart de `repair_box` à chaque Play (`UsesSave`, événement `Changed`).
- `TutoReply.cs` : les classes JSON de `POST /tuto/advance`.
- `TutoTransitions.cs` : les passages d'étape : quitter ou rejoindre un lieu (un écran, ou une pièce `room:N`) fait avancer l'étape courante (`fin` quitté, `reparateur` rejoint puis quitté, `room:2` rejoint). Il suit `ScreenRouter` et `RoomPager` ; le lieu de départ du jeu ne compte pas.

## Pourquoi

- Elle a dit : le serveur fait foi, le jeu n'écrit jamais la sauvegarde. Le jeu demande, le serveur avance l'étape (`GameSrv`, `POST /tuto/advance`).
