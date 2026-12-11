# Slot

Le poste de l'Atelier.

- `RepairSlot.cs` : le composant du poste. Libre, il ouvre le choix de la voiture. En cours, il montre le minuteur ; à zéro, `RepairCalls.Check` est réessayé jusqu'à une réponse, avec la roue `loading` à la place du temps. Si `finished` est vrai le poste propose « Récupérer » ; sinon le décompte repart de la sauvegarde renvoyée, avec au moins 2 s avant le prochain `Check`.
- `RepairCountdown.cs` : le temps restant, de `started_ms + duration_ms` sur `ServerClock.Now`, écoulé ensuite localement.
- `RepairActions.cs` : les boutons du poste (choisir, récupérer, accélérer). Pendant l'appel, la roue `acting` tourne (sous `Inner`, après `Lift`, donc jamais recouverte par le pont) et les boutons sont désactivés (pas de double envoi) ; en cas d'échec, l'objet `error` (même place) s'affiche. L'appel passe par `EventGate.Watch` : une étape du tuto touchée sur ce bouton n'avance pas si l'appel échoue. Après un `Collect` réussi, un toucher dans les 0,6 s qui suivent est ignoré, pour que le poste redevenu libre n'ouvre pas `item-select` sous le doigt.
