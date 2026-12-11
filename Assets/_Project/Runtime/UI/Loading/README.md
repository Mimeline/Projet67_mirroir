# Loading

`Spinner` : la roue de chargement unique du projet (décision D8 du plan de la passe 1). Elle fait tourner l'image de l'objet où elle est posée, tant que cet objet est actif.

## Usage

- Poser `Spinner` sur un objet qui porte une `Image`, laisser l'objet inactif.
- Dans le composant qui attend, un champ `[SerializeField] Spinner loading;`, puis `loading.Show()` avant l'attente et `loading.Hide()` à la réponse.
- Sans code : activer ou désactiver l'objet suffit, la rotation tourne tant qu'il est actif.
- Elle tourne en temps non écoulé (`unscaledDeltaTime`) ; la vitesse se règle dans `degreesPerSecond` (360 par défaut).

## Pourquoi

- Décision D8 : un widget unique, rotation d'une image existante. L'image posée aujourd'hui est `Content/Sprites/Icons/SkipNext.png`, la seule icône du projet ; une icône de roue dédiée reste à fournir.
