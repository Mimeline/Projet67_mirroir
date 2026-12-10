# Scenes

- `Root.unity` : scène permanente, jamais déchargée.
- `UI/` : les UI et HUD.
- `Enviro/` : les environnements 3D, avec l'éclairage intégré.

## Convention de Z de l'UI

Dans la scène `UI`, l'ordre se règle par l'ordre des enfants du canvas `UI` : le dernier est dessiné par-dessus. De l'arrière vers l'avant :

1. `Avatars` : les personnages du dialogue (prefab `Stage`), derrière tout le reste.
2. `Rooms` : les pièces et leurs éléments.
3. `Screens` : les écrans de détail.
4. `Dialogs` : la bulle et la main, un seul élément pour toute la scène.
5. `Frame` : barre du haut, barre du bas, menu.

Un élément passe donc par-dessus Frank s'il est dans `Rooms`, `Screens` ou `Frame`, et la bulle passe par-dessus tout sauf le cadre. Le cadre est masqué quand un écran de détail est ouvert, donc la bulle reste visible par-dessus l'écran.

Dans une page, un élément est dessiné par-dessus ceux qui le précèdent dans la hiérarchie. Un élément qui doit passer par-dessus plusieurs pages, ou par-dessus Frank, va dans un calque dédié de cette liste, jamais dans une page.
