# Choice

Un choix entre plusieurs boutons.

- `Choice.cs` : le bouton touché devient actif (doré `Palette.Gold`, libellé `Palette.OnGold`), les autres deviennent inactifs (`Palette.Secondary`, libellé blanc) ; `selected` règle l'option de départ, `Select(i)` change le choix, `Selected` le donne. `Changed` est levé à chaque sélection, avec l'index du bouton, pour qui doit suivre le choix.

Pourquoi : le joueur voit toutes les options à la fois, avec celle qui est choisie mise en évidence (la voiture à la casse ou au garage, sur l'écran de fin d'une box).

Les couleurs viennent de `Common/Colors/Palette` ; elles ne sont pas sérialisées, donc les anciennes valeurs 595959 des prefabs `fin` et `prix` sont ignorées.
