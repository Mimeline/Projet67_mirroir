# project

Ce que toutes les règles partagent : où est le projet, comment lire un fichier, et le type `Violation` (chemin, ligne, règle).

- `paths.py` : chemins du projet (`Assets/_Project`, racine d'assembly `Runtime/`), liste des `.cs`, lecture en UTF-8 avec ou sans BOM.
- `violation.py` : le type `Violation`.

Ce dossier ne dépend d'aucun autre : il est la feuille de l'arbre, ce qui évite qu'un dossier de règles passe par un autre pour atteindre ces outils.
