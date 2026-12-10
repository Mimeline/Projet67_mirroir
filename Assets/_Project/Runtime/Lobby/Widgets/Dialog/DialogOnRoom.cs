// Montre la bulle quand la pièce indiquée est la pièce courante, la cache sinon.
// Avec une situation, la réplique vient du Sheet ; sans, la bulle garde son texte.
using UnityEngine;

namespace Project.Lobby
{
    [RequireComponent(typeof(Dialog))]
    public class DialogOnRoom : MonoBehaviour
    {
        [SerializeField] int room;
        [SerializeField] string situation;
        [SerializeField] string variant;

        Dialog dialog;

        void Awake()
        {
            dialog = GetComponent<Dialog>();
        }

        void OnEnable()
        {
            RoomPager.Changed += Follow;
        }

        void OnDisable()
        {
            RoomPager.Changed -= Follow;
        }

        void Follow(int current)
        {
            if (current != room)
            {
                dialog.Hide();
            }
            else if (string.IsNullOrEmpty(situation))
            {
                dialog.Show();
            }
            else
            {
                dialog.Say(situation, variant);
            }
        }
    }
}
