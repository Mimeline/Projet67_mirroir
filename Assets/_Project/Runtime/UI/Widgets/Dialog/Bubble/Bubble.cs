// Une bulle du dialogue : son texte, le nom du personnage et, selon le type, son petit avatar.
// Dialog en porte une par type et n'en montre qu'une à la fois.
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class Bubble : MonoBehaviour
    {
        [SerializeField] Text text;
        [SerializeField] Text nameLabel;
        [SerializeField] Image avatar;

        public RectTransform Rect
        {
            get
            {
                return (RectTransform)transform;
            }
        }

        public void Fill(
            string speaker,
            string line,
            Sprite portrait)
        {
            nameLabel.text = speaker;
            text.text = line;
            if (avatar != null)
            {
                avatar.sprite = portrait;
                avatar.enabled = portrait != null;
            }
        }

        public void SetText(string line)
        {
            text.text = line;
        }
    }
}
