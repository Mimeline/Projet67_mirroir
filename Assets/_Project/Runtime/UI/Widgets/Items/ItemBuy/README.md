# ItemBuy

L'écran `item-buy` : l'achat intermédiaire. Toucher une offre de la boutique l'ouvre en grand (image, nom, contenu) avec le prix sur l'unique bouton ; toucher ce bouton confirme, le retour revient à la boutique.

- `ItemOffer.cs` : l'offre montrée (`title`, `detail`, `price`, `image`).
- `ItemBuy.cs` : `ItemBuy.Open(offer, confirmed, backScreen)` ouvre l'écran, le remplit et appelle `confirmed` au toucher du bouton.

Le bouton s'appelle `Cta 4` sous `Screens/item-buy/Column/Body` : la main de Frank le désigne depuis le Sheet.

## Pourquoi

- Elle a dit : la boutique de box a besoin d'un écran intermédiaire pour l'achat, comme dans Clash Royale.
