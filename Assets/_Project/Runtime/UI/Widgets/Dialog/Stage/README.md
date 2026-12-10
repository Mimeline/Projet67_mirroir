# Stage

Les avatars du dialogue : jusqu'à trois personnages à la fois, chacun dans un emplacement fixe.

- `Stage.cs` : trois emplacements nommés (gauche, centre, droite) et la distribution (`cast`, nom du personnage, son sprite par défaut et son portrait facultatif pour la bulle `Message`). `Present(gauche, centre, droite)` met un personnage dans chaque emplacement (vide : emplacement libre) ; `Apply(réplique)` met en avant celui qui parle ; les autres sont assombris, ou cachés si la règle alterne (`alternate`) : deux avatars en positions opposées, un seul visible à la fois, celui qui parle.
- `Avatar.cs` : un emplacement : le sprite du personnage ; l'avatar qui ne parle pas est assombri ou caché.

Pourquoi : un lieu peut réunir plusieurs personnages. Les emplacements se règlent une fois dans le prefab (position, taille), et le code dit seulement qui va où.
