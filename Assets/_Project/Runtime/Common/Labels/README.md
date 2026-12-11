# Labels

- `CarLabels.cs` : les mots français de la rareté (`common` Commune, `rare` Rare) et de l'état (`damaged` Cassée, `wreck` Épave) d'une voiture. Les autres valeurs donnent « Lorem ipsum » (`InventoryCatalog.Missing`). Le garage, la révélation et la fin la lisent ; il n'y a pas d'autre table.
- `TagLabel.cs` : écrit le texte d'un tag et règle le `LayoutElement` du tag sur la largeur du texte plus 20 (marges de 10). Le `Tag.prefab` partagé n'est pas modifié.

## Pourquoi

- D31 (décision de la nuit, mots à valider par Selixy) : les mots sont ceux déjà en place au garage, sans mot inventé.
- Le dossier est dans `Common/` pour que `Boxes/` et `Garage/` le lisent sans cycle (`Garage/` lit déjà `Boxes/Opening/Data`).
