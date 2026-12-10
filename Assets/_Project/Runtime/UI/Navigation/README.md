# Navigation

- `ScreenRouter.cs` : `Open(nom)` affiche un écran de détail, `Back(pièce)` revient au bâtiment, `ToggleMenu()`.
- `ScreenPage.cs` : nom d'un écran ; le routeur les retrouve seul dans la scène.
- `NavAction.cs` : action d'un bouton (ouvrir, retour, pièce, menu), sans référence à la scène, donc utilisable dans un prefab.
- `NavWhenAllFlipped.cs` : ouvre un écran quand toutes les bascules (`Flip`) enfants sont basculées, après un court délai (les cartons d'une box vidés) ; remet les bascules à zéro à chaque ouverture.
- `Pager/` : `RoomPager` (défilement des pièces 2D, glissement), `Swipe`, `PagerTabs` (barre du bas).
