// Un emplacement d'avatar : montre un personnage (son sprite par défaut), puis la pose et l'expression de ses répliques.
// Un avatar qui ne parle pas est assombri, ou caché quand la scène alterne les avatars.
using System;
using Project.Sheets;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class Avatar : MonoBehaviour
    {
        [SerializeField] Image body;
        [SerializeField] Image expression;
        [SerializeField] float dimmed = 0.6f;

        public string Character { get; private set; } = "";

        public void Set(string character, Sprite sprite)
        {
            Character = character;
            body.sprite = sprite;
            body.color = Color.white;
            body.gameObject.SetActive(true);
            expression.enabled = false;
            gameObject.SetActive(true);
        }

        public void Clear()
        {
            Character = "";
            gameObject.SetActive(false);
        }

        public void Apply(DialogLine line, bool alternate)
        {
            var speaking = string.Equals(
                line.speaker,
                Character,
                StringComparison.OrdinalIgnoreCase);
            body.gameObject.SetActive(speaking || !alternate);
            body.color = speaking ? Color.white : new Color(
                dimmed,
                dimmed,
                dimmed,
                1f);
            if (speaking)
            {
                Replace(body, Portraits.Pose(line.speaker, line.pose));
                Replace(expression, Portraits.Expression(line.speaker, line.expression));
            }
        }

        static void Replace(Image image, Sprite sprite)
        {
            if (sprite != null)
            {
                image.sprite = sprite;
            }
            image.enabled = image.sprite != null;
        }
    }
}
