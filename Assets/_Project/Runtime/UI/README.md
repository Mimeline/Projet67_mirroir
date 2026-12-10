# UI

Comportements de la maquette « dépôt en coupe » : changer de pièce, ouvrir un écran, basculer deux états.

- `Navigation/` : `ScreenRouter` (écrans de détail), `RoomPager` (défilement des pièces et glissement), `Swipe`, `PagerTabs` (barre du bas).
- `Focus/` : `InputFocus`, le verrou d'entrée (une seule action possible, les autres entrées sont ignorées).
- `Widgets/` : `Flip` (bascule), `Countdown` (minuteur), `UiGradient` (dégradé), `Fade` (fondu).

Pourquoi : la maquette se modifie à la main dans l'éditeur, sans asset ; les boutons appellent ces composants par leurs événements `onClick`.
