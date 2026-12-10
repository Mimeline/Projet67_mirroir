# Dialog

Le dialogue : la bulle et la main forment un élément unique de la scène (calque `Dialogs`), les avatars un autre (calque `Avatars`, derrière les pièces), pas une partie des pages. Texte, pose et expression viennent du Google Sheet.

- `Dialog.cs` : prefab `Widgets/Dialog` ; `Say(situation, variante)` joue une réplique de l'onglet `Dialogs`, `Show(texte)` un texte libre, `Hide()` la cache, `Use(type)` choisit le type de bulle montré.
- `Hand.cs` : la main du dialogue, qui désigne un élément à toucher : `PointAt(cibles)` la pose au-dessus de chaque cible tour à tour (pointe en bas) en pulsant vers elle, au-dessus de tout, bulle comprise (une règle donne une cible, ou les enfants d'un élément avec `handEach`), `Hide()` la cache. Tant qu'elle désigne une cible, seule cette cible reçoit les entrées (`InputFocus`) ; dès qu'elle est touchée, la main passe à la suivante, puis disparaît et libère les entrées.
- `Stage/` : les avatars, jusqu'à trois à la fois dans trois emplacements fixes (gauche, centre, droite).
- `Bubble/` : les types de bulle : `Speech` (avec flèche) et `Message` (avatar et nom du personnage, sans flèche).
- `Director/` : le régisseur du dialogue.
  - `DialogDirector.cs` : sur le calque `Dialogs` ; selon la pièce ou l'écran ouvert et le contexte du dialogue, joue la bonne réplique à la bonne place. Sans règle pour le lieu, la bulle se cache.
  - `DialogContext.cs` : le contexte du dialogue, un texte posé de l'extérieur (`Set`, `Current`, `Changed`) qui choisit la variante d'une règle ; le dialogue ne sait pas qui le pose.
  - `Rules/` : `DialogRule` (une règle par lieu : réplique fixe ou par contexte (`variants`), avatars, `alternate`, cible de la main depuis le canvas `UI`, plusieurs cibles séparées par `;`, type de bulle, côté et décalages), `DialogRules` (règles posées de l'extérieur, celles d'un event d'abord) et `DialogAuto` (déduit la mise en page d'une règle `auto` : bulle de parole dans une pièce, message dans un écran, du côté opposé à la cible de la main ; l'avatar est celui qui parle, à droite).
  - `ContextGate.cs` : grise un bouton (`target`) et cache un objet (`hidden`) quand le contexte du dialogue est l'un des contextes de `disabledIn`, les rétablit sinon ; sans savoir qui pose le contexte.

Pourquoi : la bulle n'appartient à aucune page. Elle se règle à un seul endroit (les règles du régisseur) et passe toujours au-dessus des pièces, donc de Frank. Les répliques se modifient dans le Sheet sans toucher au jeu.
