# rules

Une règle par fichier, chacune rend une liste de `Violation` (chemin, ligne, règle).

- `collect.py` : chemins du projet, type `Violation`, lecture des fichiers.
- `files.py` : lignes par fichier, fonctions par fichier, lignes par fonction.
- `comments.py` : commentaires hors de l'en-tête de 3 lignes.
- `folders.py` : éléments de code par dossier, `README.md` par dossier.
- `metas.py` : `.meta` manquant ou orphelin.
