# Focus

Le verrou d'entrée de l'interface.

- `FocusState.cs` : l'état du verrou (cible posée, appui commencé) et ses lectures `Locked`, `Pressing`, `Pressed`, `Blocking`, `Inert` (la cible est un bouton grisé).
- `InputFocus.cs` : `Lock(cible)` ne laisse passer que les appuis sur la cible (filtre de raycast posé sur le canvas, et `Blocking` lu par le glissement des pièces) ; `Release()` le lève ; `Pressing` dit qu'un appui commencé sur la cible a eu lieu, même si le toucher a déjà changé d'écran et désactivé la cible. Le verrou se lève au relâché sur la cible si l'appui avait commencé dessus. « Grisé » (`Inert`) se lit à l'appui, jamais au relâché : le `onClick` part au relâché, dans l'`Update` de l'EventSystem, avant `InputFocus.LateUpdate`, et grise déjà le bouton ; tester au relâché empêchait la main de finir. Un appui sur un bouton grisé ne compte pas.

Pourquoi : quand une action est désignée au joueur, c'est la seule qu'il peut faire ; le comportement est le même partout, il ne se refait pas bouton par bouton.
