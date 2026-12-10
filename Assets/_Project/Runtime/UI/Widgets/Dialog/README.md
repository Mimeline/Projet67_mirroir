# Dialog

Bulle de dialogue qui apparaît et disparaît, dont le texte, la pose et l'expression viennent du Google Sheet.

- `Dialog.cs` : prefab `Widgets/Dialog` ; `Say(situation, variante)` joue une réplique de l'onglet `Dialogs`, `Show(texte)` un texte libre, `Hide()` la cache.
- `Fade.cs` : fondu avec léger zoom d'un `CanvasGroup`, utilisé par la bulle.
- `Speaker.cs` : change la pose et l'expression d'un personnage (deux images superposées) quand la réplique est de son nom.
- `DialogOnRoom.cs` : montre la bulle quand la pièce indiquée est la pièce courante du `RoomPager`, la cache sinon ; avec une situation, la réplique vient du Sheet.

Pourquoi : les répliques se modifient dans le Sheet sans toucher au jeu ; les variantes d'une même situation se choisissent par le code.
