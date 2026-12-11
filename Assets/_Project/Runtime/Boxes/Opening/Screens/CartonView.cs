// Un carton de la rangée : son contenu est écrit sur sa face cachée, visible au retournement (bascule Flip).
// Le carton est une copie du modèle : il se remet fermé à sa création ; l'icône prend la couleur de son genre.
using Project.Boxes.Opening.Data;
using Project.Common.Colors;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Boxes.Opening.Screens
{
    public class CartonView : MonoBehaviour
    {
        const string Unnamed = "Lorem ipsum";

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
                    return Palette.Item;
                case OpeningData.KindCoins:
                    return Palette.Gold;
                case OpeningData.KindGems:
                    return Palette.Gems;
                default:
                    return Color.clear;
            }
        }
    }
}
