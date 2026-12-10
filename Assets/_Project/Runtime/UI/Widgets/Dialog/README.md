# Dialog

Le dialogue : la bulle et la main forment un élément unique de la scène (calque `Dialogs`), les avatars un autre (calque `Avatars`, derrière les pièces), pas une partie des pages. Les textes viennent du Google Sheet (par le serveur).

- `Dialog.cs` : prefab `Widgets/Dialog` ; `Say(situation, variante)` joue une réplique de l'onglet `Dialogs`, `Show(texte)` un texte libre, `Hide()` la cache, `Use(type)` choisit le type de bulle montré.
- `Hand.cs` : la main du dialogue, qui désigne un élément à toucher : `PointAt(cibles)` la pose au-dessus de chaque cible tour à tour (pointe en bas) en pulsant vers elle, au-dessus de tout, bulle comprise (une règle donne une cible, ou les enfants d'un élément avec `handEach`), `Hide()` la cache. Tant qu'elle désigne une cible, seule cette cible reçoit les entrées (`InputFocus`) ; dès qu'elle est touchée, la main passe à la suivante, puis disparaît et libère les entrées.
- `Stage/` : les avatars, jusqu'à trois à la fois dans trois emplacements fixes (gauche, centre, droite).
- `Bubble/` : les types de bulle : `Speech` (avec flèche) et `Message` (avatar et nom du personnage, sans flèche).
- `Director/` : le régisseur du dialogue.
  - `DialogDirector.cs` : sur le calque `Dialogs` ; selon la pièce ou l'écran ouvert et le contexte du dialogue, joue la bonne réplique à la bonne place. Sans règle pour le lieu, la bulle se cache.
  - `DialogContext.cs` : le contexte du dialogue, un texte posé de l'extérieur (`Set`, `Current`, `Changed`) qui choisit la variante d'une règle ; le dialogue ne sait pas qui le pose.
  - `DialogRules.cs` : les règles posées de l'extérieur (`Set`, `Remote`, `Changed`), par exemple celles d'un event du serveur ; elles passent avant celles de la scène.
  - `ContextGate.cs` : grise un bouton (`target`) et cache un objet (`hidden`) quand le contexte du dialogue est l'un des contextes de `disabledIn`, les rétablit sinon ; sans savoir qui pose le contexte.
  - `DialogRule.cs` : une règle par lieu (`room:2` pour une pièce, le nom de l'écran sinon) : réplique fixe ou une par contexte (`variants`), personnage de chaque emplacement (`left`, `center`, `right`, vide : emplacement libre), `alternate` (un seul avatar visible à la fois, celui qui parle), chemin de l'élément que la main désigne (depuis le canvas `UI`, vide : pas de main), type de bulle (`bubble`), bulle en haut ou en bas et ses décalages (`offset`, `offsetX`). Chaque variante peut avoir sa propre cible de la main ; plusieurs cibles s'écrivent séparées par `;` et la main les vise l'une après l'autre.

Pourquoi : la bulle n'appartient à aucune page. Elle se règle à un seul endroit (les règles du régisseur) et passe toujours au-dessus des pièces, donc de Frank. Les répliques se modifient dans le Sheet sans toucher au jeu.
