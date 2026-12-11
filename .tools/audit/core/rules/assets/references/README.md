# references

Un champ de MonoBehaviour dont la valeur `{fileID: N}` vise un objet local `--- !u!1 &N` (GameObject) alors que le script le déclare d'un autre type que `GameObject` donne une référence nulle et une `NullReferenceException` à l'exécution : c'est une erreur.

- `scripts.py` : table `guid` (du `.cs.meta`) vers les champs du script (`[SerializeField]` et champs publics ; pour `T[]` et `List<T>`, le type de l'élément).
- `documents.py` : lit un prefab ou une scène : classe de chaque objet, références locales de chaque MonoBehaviour (champ et liste).
- `check.py` : croise les deux et rend les violations.

Limites : seuls les champs déclarés dans le script désigné sont contrôlés (pas ceux d'une classe parente) ; les références vers un autre fichier (`guid`) et les surcharges de `PrefabInstance` ne sont pas lues.
