# Rules

Les règles de dialogue, une par lieu.

- `DialogRule.cs` : la règle d'un lieu (`room:N` pour une pièce, le nom d'un écran sinon) : réplique fixe ou par contexte (`variants`), avatars, `alternate`, cible de la main, type de bulle, côté et décalages. `SituationFor` et `HandPathFor` choisissent la valeur de la variante du contexte, sinon celle de la règle.
- `DialogVariant.cs` : la réplique et la cible de la main propres à un contexte.
- `DialogTargets.cs` : les cibles de la main d'une règle, depuis le canvas `UI` ; plusieurs chemins séparés par `;`, un chemin finissant par `/*` vise ses enfants un par un ; un chemin introuvable est journalisé une fois (`Debug.LogWarning`) ; les cibles masquées restent dans la liste (un menu fermé ne doit pas faire disparaître sa tuile) : `Hand` saute une cible masquée en passant à la suivante.
- `DialogRules.cs` : les règles posées de l'extérieur, celles d'un event d'abord.
- `DialogAuto.cs` : déduit la mise en page d'une règle `auto` : bulle de parole dans une pièce, message dans un écran, au bord, haut ou bas, qui recouvre le moins la cible de la main et les boutons actifs ; l'avatar est celui qui parle, à droite.
