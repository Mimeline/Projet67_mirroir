// Une carte de la grille : nom, rareté et quantité ; une carte non vue montre sa silhouette et des « ? ».
using Project.Inventory.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Inventory
{
    public class InventoryCard : MonoBehaviour
    {
        [SerializeField] Text nameLabel;
        [SerializeField] Text rarityLabel;
        [SerializeField] Text quantityLabel;
        [SerializeField] GameObject silhouette;

        public void Show(InventoryEntry entry)
        {
            gameObject.name = "Item " + entry.id;
            nameLabel.text = entry.name;
            rarityLabel.text = entry.rarity;
            quantityLabel.text = entry.seen ? entry.quantity.ToString() : "";
            silhouette.SetActive(!entry.seen);
        }
    }
}
