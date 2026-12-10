# Tuto

Le tuto du début, côté jeu : l'étape courante. Chaque étape est publiée dans le contexte du dialogue (`DialogContext`), dont les règles choisissent la réplique.

- `TutoSteps.cs` : les étapes (`wreck`, `damaged`, `random_boxes`, `done`), `Current` (lue dans le drapeau `tuto_step` de la sauvegarde ; absent : `wreck`) et `Advance(finished)` (demande au serveur de passer à l'étape suivante, puis applique la sauvegarde qu'il renvoie). Dans l'éditeur, pas de sauvegarde ni de serveur : l'étape vit en mémoire et repart de `wreck` à chaque Play (`UsesSave`, événement `Changed`).
- `TutoReply.cs` : les classes JSON de `POST /tuto/advance`.
- `TutoAdvanceOnLeave.cs` : fait avancer le tuto quand le joueur quitte l'écran de fin d'une box (`fin`), en suivant `ScreenRouter` : l'étape reste la même pendant tout l'écran de fin.

## Pourquoi

- Elle a dit : le serveur fait foi, le jeu n'écrit jamais la sauvegarde. Le jeu demande, le serveur avance l'étape (`GameSrv`, `POST /tuto/advance`).
