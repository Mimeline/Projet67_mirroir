# Rows

Les lignes de la pièce Vente, une par vente de la clé `sales`.

- `SaleRowView.cs` : sur la ligne `SaleRow`, son index dans la liste (`index`, réglé par instance dans `Room Vente`), le nom de la voiture, le prix, le nombre d'offres, l'offre et son groupe ; il se remet à jour à chaque sauvegarde. Sans vente à cet index, la ligne est cachée. Un clic sur la ligne désigne la vente et ouvre l'écran `offres`.
- `SaleNames.cs` : le nom d'une voiture mise en vente. La vente ne garde que l'identifiant de la voiture, qui sort de `cars` : le nom (onglet `Cars` du Sheet) est retenu quand la voiture est choisie pour la vente (`SaleStart`). Une vente d'une autre session affiche « Voiture n° » et l'identifiant.
- `SaleSummary.cs` : l'en-tête de la pièce Vente : le nombre de ventes et le texte « Lorem ipsum » quand il n'y en a aucune.
- `SaleSee.cs` : bouton Voir : désigne la vente et ouvre l'écran `offre-1`.
- `SaleAccept.cs` : bouton Accepter : accepte la première offre de la ligne.
