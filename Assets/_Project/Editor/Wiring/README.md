# Wiring

Le câblage des écrans de box et de l'inventaire, fait par script pour être relu et relancé.

- `Wire.cs` : point d'entrée `Run()` ; enchaîne les renommages, `box`, `revelation`, `fin` (puis `FinCarPin`), `inventaire`, puis la scène.
- `Renaming.cs` : renomme les anciens objets français des prefabs déjà câblés (`Carton modèle`, `Ligne modèle`, `Erreur`, `Garder`, `Vendre`, `Carte modèle`) en `CartonTemplate`, `RowTemplate`, `Error`, `Keep`, `Sell`, `CardTemplate` ; sans effet s'ils sont déjà renommés.
- `SceneWiring.cs` : pose l'instance de `inventaire` sous `Screens` dans `Scenes/UI/UI.unity`, inactive comme les autres écrans.
- `Screens/` : un fichier par écran.
- `Tools/` : outils communs (chemins, ouverture de prefab, liens de champs, layouts).

## Relancer

Idempotent : chaque écran est sauté s'il porte déjà son composant (`BoxScreen`, `RevealScreen`, `FinScreen`, `InventoryScreen`) ; la scène est sautée si l'instance existe. Un écran à moitié câblé après une erreur se corrige en restaurant son prefab, pas en relançant.

## Champs reliés par le script

- `BoxScreen` : `row` = `Cartons`, `template` = `CartonTemplate`, `error` = `Error` (créé à la relance si absent), `loading` = `Spinner`.
- `CartonView` (sur `CartonTemplate`) : `kind` = `Loot/Label 1`, `icon` = `Loot/Icon`, `content` = `Loot/Label 2`.
- `RevealScreen` : `model`, `rarity`, `state`, `windshield`, `engine`, `body`, `tires` vers les `Label` correspondants.
- `FinScreen` : `coins`, `gems`, `items` (= `Rows`), `itemTemplate` (= `RowTemplate`), `carPanel` (= `Voiture`), `car` (le `Choice`, options remises dans l'ordre Keep, Scrap, `selected` = 0), `carName`, `carState`.
- `FinItemRow` (sur `RowTemplate`) : `label`, `choice` (options Garder, Vendre).
- `StockNext` (sur `Finish`) : `loading`, `error`.
- `InventoryScreen` : `grid`, `template`, `counter`, `loading`, `empty`.
- `InventoryCard` : `nameLabel`, `rarityLabel`, `quantityLabel`, `silhouette`.

## Pourquoi

- L'écran `inventaire` est créé et branché ; aucun bouton ne l'ouvre : son emplacement n'est pas encore décidé.
- `inventaire.prefab` est une copie de `box-choix.prefab` (titre, `Back`, `Scroll/Content`, grille) : même squelette que les autres écrans.
- Sur `fin`, `Items` et `Gains` vont dans un `Scroll/Content` (layout vertical) et `Voiture` est posée au-dessus, directement sous `Body`, pour que les chemins de main du Sheet (`Body/Voiture/Choice/Scrap`, `Keep`) existent ; `Spacer` est supprimé et `Finish` est ancré en bas.
