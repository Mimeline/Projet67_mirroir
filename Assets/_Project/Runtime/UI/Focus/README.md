# Focus

Le verrou d'entrée de l'interface.

- `FocusState.cs` : l'état du verrou (cible posée, appui commencé) et ses lectures `Locked`, `Pressing`, `Pressed`, `Blocking`, `Inert` (la cible est un bouton grisé).
- `InputFocus.cs` : `Lock(cible)` ne laisse passer que les appuis sur la cible (filtre de raycast posé sur le canvas, et `Blocking` lu par le glissement des pièces) ; `Release()` le lève ; `Pressing` dit qu'un appui commencé sur la cible a eu lieu, même si le toucher a déjà changé d'écran et désactivé la cible ; il se lève aussi quand la cible est touchée, sauf si c'est un bouton grisé (`Inert`) : le toucher ne fait alors rien et l'étape ne doit pas avancer (un appui commencé avant la pose du verrou ne compte pas).

Pourquoi : quand une action est désignée au joueur, c'est la seule qu'il peut faire ; le comportement est le même partout, il ne se refait pas bouton par bouton.
