// Une ligne d'item de l'écran de fin : son nom, sa quantité, et le choix garder (0) ou vendre (1).
// Le choix part dans OpeningChoices à chaque changement ; garder est sélectionné au départ.
using Project.Boxes.Opening.Data;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Boxes.Opening.Screens
{
    public class FinItemRow : MonoBehaviour
    {
        [SerializeField] Text label;
        [SerializeField] Choice choice;

        public void Show(string id, string name, int quantity)
        {
            label.text = quantity > 1 ? name + " x" + quantity : name;
            choice.Changed += index =>
            {
                var sold = index == 1;
                OpeningChoices.SetItem(
                    id,
                    sold ? OpeningChoices.Sell : OpeningChoices.Keep);
            };
            choice.Select(0);
        }
    }
}
