# Router

Les écrans de détail et le lieu courant.

- `ScreenRouter.cs` : `Open(nom)` affiche un écran de détail, `Back(pièce)` revient au bâtiment, `ToggleMenu()`. `Changed` signale l'écran ouvert (`null` au retour).
- `ScreenPage.cs` : nom d'un écran ; le routeur les retrouve seul dans la scène.
- `PlaceTracker.cs` : le lieu courant (`Current`), le nom de l'écran ouvert, sinon `room:N` (`RoomPrefix`) ; `Changed` signale tout changement d'écran ou de pièce. Lu par le régisseur du dialogue et par `EventTap`.
