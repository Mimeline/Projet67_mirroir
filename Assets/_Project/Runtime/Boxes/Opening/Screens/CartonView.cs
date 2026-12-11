// Un carton de la rangée : son contenu est écrit sur sa face cachée, visible au retournement (bascule Flip).
// Le carton est une copie du modèle : il se remet fermé à sa création ; l'icône prend la couleur de son genre.
using Project.Boxes.Opening.Data;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Boxes.Opening.Screens
{
    public class CartonView : MonoBehaviour
    {
        const string Unnamed = "Lorem ipsum";

        static readonly Color ItemColor = new Color32(0xAA, 0xB3, 0xC5, 0xFF);
        static readonly Color CoinsColor = new Color32(0xFF, 0xC5, 0x31, 0xFF);
        static readonly Color GemsColor = new Color32(0x2F, 0xA8, 0xFF, 0xFF);

        [SerializeField] Text kind;
        [SerializeField] Image icon;
        [SerializeField] Text content;

        public void Show(string cartonKind, string text)
        {
            kind.text = IsKnown(cartonKind) ? cartonKind : Unnamed;
            icon.color = ColorOf(cartonKind);
            content.text = text;
            var flip = GetComponentInChildren<Flip>(true);
            if (flip != null)
            {
                flip.Close();
            }
        }

        static bool IsKnown(string cartonKind)
        {
            return cartonKind == OpeningData.KindItem
                || cartonKind == OpeningData.KindCoins
                || cartonKind == OpeningData.KindGems;
        }

        static Color ColorOf(string cartonKind)
        {
            switch (cartonKind)
            {
                case OpeningData.KindItem:
                    return ItemColor;
                case OpeningData.KindCoins:
                    return CoinsColor;
                case OpeningData.KindGems:
                    return GemsColor;
                default:
                    return Color.clear;
            }
        }
    }
}
