// Compte à rebours d'une réparation, affiché en minutes et secondes.
// Local à la scène : le vrai temps vient du serveur.
using UnityEngine;
using UnityEngine.UI;

namespace Project.Lobby
{
    public class Countdown : MonoBehaviour
    {
        [SerializeField] Text label;
        [SerializeField] float seconds = 134f;

        public void Setup(Text text, float start)
        {
            label = text;
            seconds = start;
            Refresh();
        }

        void Update()
        {
            seconds = Mathf.Max(0f, seconds - Time.deltaTime);
            Refresh();
        }

        void Refresh()
        {
            var total = (int)seconds;
            label.text = $"{total / 60:00}:{total % 60:00}";
        }
    }
}
