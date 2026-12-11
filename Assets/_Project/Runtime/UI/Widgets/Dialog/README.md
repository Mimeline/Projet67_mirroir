# Dialog

Le dialogue : la bulle et la main forment un élément unique de la scène (calque `Dialogs`), les avatars un autre (calque `Avatars`, derrière les pièces), pas une partie des pages. Texte, pose et expression viennent du Google Sheet.

- `Dialog.cs` : prefab `Widgets/Dialog` ; `Say(situation, variante)` joue une réplique de l'onglet `Dialogs`, `Show(texte)` un texte libre, `Hide()` la cache, `Use(type)` choisit le type de bulle montré.
- `Hand/` : la main du dialogue, qui désigne un élément à toucher (`Hand`, `HandSteps`).
- `Stage/` : les avatars, jusqu'à trois à la fois dans trois emplacements fixes (gauche, centre, droite).
- `Bubble/` : les types de bulle : `Speech` (avec flèche) et `Message` (avatar et nom du personnage, sans flèche).
- `Director/` : le régisseur du dialogue.
  - `DialogDirector.cs` : sur le calque `Dialogs` ; selon le lieu courant (`PlaceTracker`) et le contexte du dialogue, joue la bonne réplique à la bonne place. Sans règle pour le lieu, la bulle se cache.
  - `DialogContext.cs` : le contexte du dialogue, un texte posé de l'extérieur (`Set`, `Current`, `Changed`) qui choisit la variante d'une règle ; le dialogue ne sait pas qui le pose.
  - `Rules/` : les règles de dialogue, voir son `README.md`.
  - `ContextGate.cs` : grise un bouton (`target`) et cache un objet (`hidden`) quand le contexte du dialogue est l'un des contextes de `disabledIn`, les rétablit sinon ; sans savoir qui pose le contexte.

Pourquoi : la bulle n'appartient à aucune page. Elle se règle à un seul endroit (les règles du régisseur) et passe toujours au-dessus des pièces, donc de Frank. Les répliques se modifient dans le Sheet sans toucher au jeu.
