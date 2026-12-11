# code

Règles sur le texte des `.cs`.

- `files.py` : lignes par fichier, fonctions par fichier, lignes par fonction.
- `comments.py` : commentaires hors de l'en-tête de 3 lignes.
- `packed.py` : définitions tassées sur une seule ligne (seuils dans `csharp/groups.py`). `check_packed` est bloquante ; `list_packed`, utilisée par `--tassees`, y ajoute les formes `block` et `arrow`, relevées seulement, et rend toujours 0.
- `python_packed.py` : mêmes seuils sur le Python, lus dans l'arbre `ast`.
