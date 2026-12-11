# audit

Audit automatique du C# de `Assets/_Project/**` (hors `Assets/Dev/`). Il ne corrige rien : il liste les dépassements et rend un code de sortie non nul s'il y en a.

Lancement, depuis la racine du dépôt (racine facultative en argument) :

```
python3 -I .tools/audit
python3 -I -m unittest discover -s .tools/audit/tests -t .tools/audit
```

Sortie : une ligne `chemin:ligne: règle` par dépassement, puis le total. Code 0 seulement sans dépassement.

- `__main__.py` : point d'entrée.
- `report.py` : réunit les règles et imprime le rapport.
- `csharp/` : lecture du C# (`lexer.py` retire commentaires et chaînes, `blocks.py` classe les accolades, `functions.py` relève les fonctions).
- `rules/` : une règle par fichier.
- `tests/` : chaque règle est prouvée capable d'échouer sur du code fictif écrit dans un dossier temporaire.

## Règles

- Fichier : 200 lignes au plus ; 5 fonctions au plus.
- Fonction : 50 lignes au plus, de la ligne de son en-tête (attributs exclus) à son accolade fermante.
- Commentaires : aucun, sauf un en-tête de 3 lignes au plus, en commentaires contigus depuis la ligne 1.
- Dossier de code (qui contient du `.cs`, à tout niveau) : 5 éléments au plus, soit les `.cs` et les sous-dossiers de code ; `.meta`, `README.md` et `.asmdef` ne comptent pas. `Assets/_Project/Runtime/`, racine de l'assembly, est hors de cette limite (décision D19 du plan) ; `Editor/` n'est pas exempté.
- Chaque dossier de code a un `README.md`.
- Chaque fichier ou dossier de `Assets/_Project` (dossier lui-même compris) a son `.meta`, et chaque `.meta` a sa cible. Les noms commençant par `.` ou finissant par `~` sont ignorés, comme Unity.

## Ce qui compte comme fonction

Méthodes, constructeurs, accesseurs à corps (`get { }`), membres à corps d'expression (`=>`, propriétés comprises), fonctions locales et lambdas à bloc (`=> { }`). Ne comptent pas : auto-propriétés (`{ get; set; }`), déclarations sans corps (interface, abstraite), lambdas d'une expression sans bloc, initialiseurs d'objet et de tableau, expressions `switch`.

Les fonctions locales et lambdas à bloc comptent dans les 5 fonctions du fichier, comme le demande le lot K6 ; l'audit d'architecture du client ne comptait que méthodes, constructeurs, accesseurs et `=>`, d'où des totaux plus élevés ici pour certains fichiers.

## Limites connues

Le relevé lit le texte, sans compilateur : chaînes (verbatim, interpolées, brutes) et caractères sont neutralisés, les directives `#` sont ignorées. Un en-tête de fonction exotique peut être mal classé ; la commande de test couvre les formes courantes.
