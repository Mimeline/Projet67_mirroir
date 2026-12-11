# core

Le programme de l'audit. `__init__.py` est son fichier d'entrée : les autres dossiers n'en atteignent le contenu que par lui.

- `report.py` : réunit les règles bloquantes, imprime le rapport et décide du code de sortie ; gère l'option `--tassees` (liste des définitions tassées seules).
- `csharp/` : lecture du C# sans compilateur.
- `project/` : chemins du projet et type `Violation`.
- `rules/` : les règles, regroupées en règles sur le code et règles sur les ressources.
