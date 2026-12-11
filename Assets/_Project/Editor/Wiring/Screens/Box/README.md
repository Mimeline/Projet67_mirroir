# Box

Câblage de `box.prefab`.

- `BoxWiring.cs` : crée `CartonTemplate` (copie de `Carton 0`, hors de `Cartons`), la grille 3 colonnes de 112x150, la roue, supprime `Carton 0` à `Carton 5` (sauté si `BoxScreen` est déjà là) ; puis, à chaque lancement, relie `CartonView.kind` et `icon` et `BoxScreen.error`.
- `BoxError.cs` : l'objet `Error` (« Lorem ipsum », 14, FF4D3A, inactif, centré) ; le toucher ramène à la pièce (`NavAction` retour). Créé une seule fois.

## Pourquoi

- Décision de la nuit, à valider par Selixy : un message d'erreur visible réutilise « Lorem ipsum » dans un objet d'erreur unique par écran.
