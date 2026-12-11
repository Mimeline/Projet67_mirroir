# Steps

L'état et le parcours des étapes d'un event.

- `EventDefs.cs` : les classes JSON (`EventDef`, `EventStep`, `EventsReply`, `EventAdvance`, `EventAdvanceReply`).
- `EventSteps.cs` : `Definitions`, `Changed`, `Advanced`, `Current`, `Step`, `Load()`, `Advance(finished)` et `Settle`. `Advance` publie `Advanced` ; `EventSync` (dossier parent) s'y abonne pour envoyer l'étape, sans que `Steps/` dépende du parent.
- `EventCursor.cs` : l'event actif (`Active`), l'étape qui suit (`Following`) la validation d'une étape avec une main (`OnHandFinished`, qui attend la fin des actions suivies par `EventGate` et n'avance pas si l'une a échoué : la main est alors reposée) et `AdvanceAt(lieu)`, qui valide l'étape de ce lieu (écran sauté) ; l'appelant l'appelle une fois la main retombée, sinon l'étape courante n'est pas encore celle du lieu.
- `EventGate.cs` : `Watch(appel)` suit un appel serveur d'une action (Atelier, mise en vente) et retient son échec ; `Running` et `TakeFailure` sont lus par `EventCursor`.
- `EventPublish.cs` : publie l'étape courante dans `DialogRules` et `DialogContext` ; remet les events à zéro à chaque démarrage.
