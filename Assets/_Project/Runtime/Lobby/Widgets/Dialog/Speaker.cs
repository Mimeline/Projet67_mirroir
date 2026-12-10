// Pose et expression d'un personnage : deux images superposées, changées par chaque réplique de son nom.
// Une pose ou une expression inconnue laisse l'image comme elle est.
using System;
using Project.Sheets;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Lobby
{
    public class Speaker : MonoBehaviour
    {
        [SerializeField] string character;
        [SerializeField] Image poseImage;
        [SerializeField] Image expressionImage;

        public void Apply(DialogLine line)
        {
            if (!string.Equals(line.speaker, character, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
            Set(poseImage, Portraits.Pose(line.speaker, line.pose));
            Set(expressionImage, Portraits.Expression(line.speaker, line.expression));
        }

        static void Set(Image image, Sprite sprite)
        {
            if (image == null)
            {
                return;
            }
            if (sprite != null)
            {
                image.sprite = sprite;
            }
            image.enabled = image.sprite != null;
        }
    }
}
