# Screens

Les écrans de la vente, branchés sur la fiche, l'écran prix et l'écran offre-1.

- `SaleStart.cs` : bouton Mettre en vente de la fiche ; désigne la voiture (`car`, à défaut celle déjà désignée au garage si elle y est encore, sinon la première) et ouvre l'écran `prix`.
- `PriceChoice.cs` : écran `prix` : valide la mise en vente au palier choisi (`Choice`, `prices` dans le même ordre que les boutons), valide l'étape du tuto posée sur `prix` au succès de `/sales/list` (`EventCursor.AdvanceAt`), puis revient au garage (`garageRoom`).
- `PriceCar.cs` : panneau voiture de `prix` : écrit le nom de la voiture désignée.
- `OfferDetail.cs` : écran `offre-1` : affiche l'acheteur, le prix de départ et le prix de la première offre de la vente désignée, et le prix dans la réplique (`replyFormat`, `{0}` pour le prix).
- `OfferList.cs` : écran `offres` : la voiture, son prix de départ et une ligne par offre de la vente désignée (trois lignes au plus ; les autres sont cachées).

## Pourquoi

- `PriceChoice` valide son étape au succès de `/sales/list`, sans attendre la fin de la main : le retour au garage peut se faire dans la même image que le toucher, et la main ne voit alors pas la fin de l'étape. Décision de la nuit, à valider par Selixy.
