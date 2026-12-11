# Rows

Les lignes de la pièce Vente, une par vente de la clé `sales`.

- `SaleRowView.cs` : sur la ligne `SaleRow`, son index dans la liste (`index`, réglé par instance dans `Room Vente`), le nom de la voiture, le prix, le nombre d'offres, l'offre et son groupe ; il se remet à jour à chaque sauvegarde. Sans vente à cet index, la ligne est cachée. Un clic sur la ligne désigne la vente et ouvre l'écran `offres`.
- `SaleSummary.cs` : l'en-tête de la pièce Vente : le nombre de ventes et le texte « Lorem ipsum » quand il n'y en a aucune.
- `SaleSee.cs` : bouton Voir : désigne la vente et ouvre l'écran `offre-1`.
- `SaleAccept.cs` : bouton Accepter : accepte la première offre de la ligne où il est posé ; sans `row`, celle de la vente désignée (`Sales.Select`), comme sur l'écran `offre-1`. Après un succès, les boutons du même conteneur (Accepter et Refuser) sont grisés : retour visuel sans texte inventé (constat V-I3).
