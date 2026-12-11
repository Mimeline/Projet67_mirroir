# .tools

Outils du projet : réglages de l'éditeur Unity lus par `selixy-unity` (outil installé sur chaque poste depuis `tools.selixy.dev`, Linux et Windows) et audit automatique du code. Les chemins propres au poste sont dans `../.env/`.

- `config.env` : réglages de l'éditeur géré, communs à tous les postes : plein écran forcé (`EDITOR_FULLSCREEN`), croix de veille dans la barre de menus (`EDITOR_SLEEP_BUTTON`). Ils ne touchent que l'éditeur lancé par selixy-unity. `SERVER_URL` : l'adresse du serveur de jeu pour les essais dans l'éditeur ; vide, c'est la prod ; on peut y mettre une autre adresse, dont une adresse locale (lue par `Assets/_Project/Editor/Server`).
- `stream-tooltip.sh` : infobulle de la tâche Run (lue par `detailCommand` de l'extension `selixy.tasks`) : adresse complète du stream vers le téléphone, recalculée toutes les 5 s. Linux seulement pour l'instant.
- `cache/` : fichiers générés par selixy-unity.
- `audit/` : audit automatique du C# du jeu (`python3 -I .tools/audit`), qui rend un code non nul au moindre dépassement des règles de code. Détail et tests dans `audit/README.md`.
