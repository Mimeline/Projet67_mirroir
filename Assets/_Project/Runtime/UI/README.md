# UI

Comportements de la maquette « dépôt en coupe » : changer de pièce, ouvrir un écran, basculer deux états.

- `Navigation/` : `ScreenRouter` (écrans de détail), `RoomPager` (défilement des pièces et glissement), `Swipe`, `PagerTabs` (barre du bas).
- `Choice/` : `Choice`, un choix entre plusieurs boutons (l'option choisie est mise en évidence).
- `Focus/` : `InputFocus`, le verrou d'entrée (une seule action possible, les autres entrées sont ignorées).
- `Loading/` : `Spinner`, la roue de chargement (voir son README).
- `Widgets/` : `Basics/` (`Flip`, `UiGradient`, `Fade`), `Frame/` (valeurs de la sauvegarde dans les barres), `Dialog/` (Frank, sa bulle et sa main, un élément unique et son régisseur).

Pourquoi : la maquette se modifie à la main dans l'éditeur, sans asset ; les boutons appellent ces composants par leurs événements `onClick`.
