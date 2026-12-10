# Bubble

Les types de bulle du dialogue.

- `BubbleKind.cs` : `Speech` (bulle avec flèche) et `Message` (avatar et nom du personnage, sans flèche).
- `Bubble.cs` : une bulle : son texte, le nom du personnage et, pour `Message`, son petit avatar. `Fill(nom, texte, portrait)` la remplit.

Pourquoi : selon la situation, la même réplique se présente autrement. Chaque type est un objet du prefab `Dialog` ; la règle du lieu choisit lequel montrer.
