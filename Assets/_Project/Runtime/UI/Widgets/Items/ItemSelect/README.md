# ItemSelect

L'écran `item-select` : une grille d'items ; toucher un item le choisit, l'écran se ferme et le joueur revient à la pièce d'origine. Pas de bouton de validation.

- `ItemChoice.cs` : un item proposé (`id`, `title`, `detail`, `image`).
- `ItemSelect.cs` : `ItemSelect.Open(items, chosen, room)` ouvre l'écran, remplit la grille en copiant le modèle `Item` et rend l'`id` touché à `chosen`. Le bouton de retour ramène à la pièce `room`. Sans item, le texte `Empty` est montré.

Les cartes s'appellent `Item 0`, `Item 1`… sous `Screens/item-select/Column/Body/Grid` : la main de Frank les désigne depuis le Sheet.

## Pourquoi

- Elle a dit : un vrai menu, un prefab « sélection d'item » réutilisé dans plusieurs contextes (choix de la voiture à réparer, items d'accélération), une simple grille, un tap choisit, rien d'autre.
