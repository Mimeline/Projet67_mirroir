# Fin

- `FinWiring.cs` : déroulé du câblage de `fin.prefab`, et le `Scroll/Content` qui empile `Voiture`, `Items`, `Gains`.
- `FinFields.cs` : liens des textes, ordre du `Choice` de la voiture, bouton `Finish` (roue, erreur).
- `FinRows.cs` : `Items/Rows`, la ligne modèle (`Keep` / `Sell`, textes « Garder » / « Vendre », en deux `Pill`) et le `Scroll`.
- `FinCarPin.cs` : sort `Voiture` du `Scroll/Content` pour la poser en haut de `Body` (hauteur 164, le `Scroll` commence dessous), afin que le chemin de la main du Sheet `Screens/fin/Column/Body/Voiture/Choice/Scrap` (et `Keep`) existe ; échoue si `Keep` ou `Scrap` manque ; sans effet si `Voiture` est déjà sous `Body`.
