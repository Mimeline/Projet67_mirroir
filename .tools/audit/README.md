# audit

Audit automatique du C# de `Assets/_Project/**` (hors `Assets/Dev/`). Il ne corrige rien : il liste les dépassements et rend un code de sortie non nul s'il y en a.

Lancement, depuis la racine du dépôt (racine facultative en argument) :

```
python3 -I .tools/audit
python3 -I -m unittest discover -s .tools/audit/tests -t .tools/audit
```

Sortie : une ligne `chemin:ligne: règle` par dépassement, puis le total. Code 0 seulement sans dépassement.

- `__main__.py` : point d'entrée ; `__init__.py` : fichier d'entrée du dossier (réexporte `main`).
- `core/` : le programme (`report.py`, `csharp/`, `project/`, `rules/`).
- `tests/` : chaque règle est prouvée capable d'échouer sur du code fictif écrit dans un dossier temporaire ; `tests/tool/` vérifie que le Python de l'outil suit les règles qu'il contrôle.

Liste des seules définitions tassées (constantes dans `core/csharp/groups.py`), qui rend toujours 0 :

```
python3 -I .tools/audit --tassees
```

## Règles

- Fichier : 200 lignes au plus ; 5 fonctions au plus.
- Fonction : 50 lignes au plus, de la ligne de son en-tête (attributs exclus) à son accolade fermante.
- Commentaires : aucun, sauf un en-tête de 3 lignes au plus, en commentaires contigus depuis la ligne 1.
- Dossier de code (qui contient du `.cs`, à tout niveau) : 5 éléments au plus, soit les `.cs` et les sous-dossiers de code ; `.meta`, `README.md` et `.asmdef` ne comptent pas. `Assets/_Project/Runtime/`, racine de l'assembly, est hors de cette limite (décision de la nuit, à valider par Selixy) ; `Editor/` n'est pas exempté.
- Chaque dossier de code a un `README.md`.
- Références sérialisées : dans les `.prefab` et `.unity` de `Assets/_Project`, un champ de MonoBehaviour dont la valeur `{fileID: N}` vise un `--- !u!1 &N` (GameObject) alors que son script le déclare d'un autre type que `GameObject` est une erreur (détail dans `core/rules/assets/references/README.md`).
- Définitions tassées (bloquantes ; `--tassees` les liste seules) : sur une seule ligne, collection ou initialiseur de 2 éléments ou plus, tuple de 2 éléments ou plus, appel ou signature de 3 arguments ou plus.
- Deux formes sont relevées par `--tassees` sans faire échouer l'audit : le bloc `{ a; b; }` de 2 instructions ou plus (les `{ get; set; }` ne comptent pas) et la signature de 3 paramètres ou plus suivie de `=>`. Décision du plan de la nuit : relevé seulement tant que des fichiers d'`Assets` les portent.
- Python de l'outil : les mêmes seuils, contrôlés par `ast` (`core/rules/code/python_packed.py`) ; le test `tests/tool/test_python_files.py` l'applique à tout le Python de l'outil, tests compris.
- Chaque fichier ou dossier de `Assets/_Project` (dossier lui-même compris) a son `.meta`, et chaque `.meta` a sa cible. Les noms commençant par `.` ou finissant par `~` sont ignorés, comme Unity.

## Ce qui compte comme fonction

Méthodes, constructeurs, accesseurs à corps (`get { }`), membres à corps d'expression (`=>`, propriétés comprises), fonctions locales et lambdas à bloc (`=> { }`). Ne comptent pas : auto-propriétés (`{ get; set; }`), déclarations sans corps (interface, abstraite), lambdas d'une expression sans bloc, initialiseurs d'objet et de tableau, expressions `switch`.

Les fonctions locales et lambdas à bloc comptent dans les 5 fonctions du fichier.

## Limites connues

Le relevé lit le texte, sans compilateur : chaînes (verbatim, interpolées, brutes) et caractères sont neutralisés, les directives `#` sont ignorées. Un en-tête de fonction exotique peut être mal classé ; la commande de test couvre les formes courantes.
