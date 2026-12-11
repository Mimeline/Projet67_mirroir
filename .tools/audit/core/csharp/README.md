# csharp

Lecture du C# sans compilateur.

- `lexer.py` : retire commentaires, chaînes, caractères et directives `#` en gardant les numéros de ligne ; rend aussi les lignes de commentaire.
- `blocks.py` : classe l'en-tête d'une accolade ouvrante : type, fonction ou autre (contrôle, initialiseur, propriété).
- `functions.py` : parcourt les accolades et rend les fonctions avec leur première et leur dernière ligne. Pour un membre `=>`, les parenthèses de la signature sont retirées avant de chercher un `=` : un paramètre à valeur par défaut ne le fait plus écarter.
- `groups.py` : relève, ligne par ligne, les groupes `( )` et `{ }` ouverts et fermés sur la même ligne, avec leur nombre d'éléments (appel, signature, tuple, collection), les blocs `{ a; b; }` (`block`) et les signatures suivies de `=>` (`arrow`) ; les lambdas ne comptent pas.
