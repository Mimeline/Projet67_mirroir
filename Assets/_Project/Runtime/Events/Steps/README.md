# Steps

L'état et le parcours des étapes d'un event.

- `EventSteps.cs` : `Definitions`, `Changed`, `Current`, `Step`, `Load()`, `Advance(finished)` et `Settle`.
- `EventCursor.cs` : l'event actif (`Active`), l'étape qui suit (`Following`) et la validation d'une étape avec une main (`OnHandFinished`).
- `EventPublish.cs` : publie l'étape courante dans `DialogRules` et `DialogContext` ; remet les events à zéro à chaque démarrage.
