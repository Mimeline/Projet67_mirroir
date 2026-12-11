# Navigation

- `Router/` : `ScreenRouter` (écrans de détail), `ScreenPage` (nom d'un écran), `PlaceTracker` (lieu courant).
- `NavAction.cs` : action d'un bouton (ouvrir, retour, pièce, menu), sans référence à la scène, donc utilisable dans un prefab.
- `NavWhenAllFlipped.cs` : ouvre un écran quand toutes les bascules (`Flip`) enfants sont basculées, après un court délai (les cartons d'une box vidés) ; remet les bascules à zéro à chaque ouverture.
- `Pager/` : `RoomPager` (défilement des pièces 2D, glissement), `Swipe`, `PagerTabs` (barre du bas).
