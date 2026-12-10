# Navigation

- `ScreenRouter.cs` : `Open(nom)` affiche un écran de détail, `Back(pièce)` revient au bâtiment, `ToggleMenu()`.
- `ScreenPage.cs` : nom d'un écran ; le routeur les retrouve seul dans la scène.
- `NavAction.cs` : action d'un bouton (ouvrir, retour, pièce, menu), sans référence à la scène, donc utilisable dans un prefab.
- `Pager/` : `RoomPager` (défilement des pièces 2D, glissement), `Swipe`, `PagerTabs` (barre du bas).
