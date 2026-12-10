# Scenes

- `Root.unity` : scène permanente, jamais déchargée.
- `UI/` : les UI et HUD.
- `Enviro/` : les environnements 3D, avec l'éclairage intégré.

## Convention de Z de l'UI

Dans la scène `UI`, l'ordre se règle par l'ordre des enfants du canvas `UI` : le dernier est dessiné par-dessus. De l'arrière vers l'avant :

1. `Rooms` : les pièces et leurs éléments.
2. `Screens` : les écrans de détail.
3. `Frame` : barre du haut, barre du bas, menu.

Le cadre est masqué quand un écran de détail est ouvert.

Dans une page, un élément est dessiné par-dessus ceux qui le précèdent dans la hiérarchie. Un élément qui doit passer par-dessus plusieurs pages va dans un calque dédié de cette liste, jamais dans une page.
