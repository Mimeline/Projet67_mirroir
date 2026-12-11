# Director

Le régisseur du dialogue.

- `DialogDirector.cs` : sur le calque `Dialogs` ; selon le lieu courant (`PlaceTracker`) et le contexte du dialogue, joue la bonne réplique à la bonne place. Sans règle pour le lieu, la bulle se cache.
- `DialogContext.cs` : le contexte du dialogue, un texte posé de l'extérieur (`Set`, `Current`, `Changed`) qui choisit la variante d'une règle ; le dialogue ne sait pas qui le pose.
- `ContextGate.cs` : grise un bouton (`target`) et cache un objet (`hidden`) quand le contexte du dialogue est l'un des contextes de `disabledIn`, les rétablit sinon.
- `Rules/` : les règles, voir son `README.md`.
