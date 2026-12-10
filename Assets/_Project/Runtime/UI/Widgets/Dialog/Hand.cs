// Main du dialogue : désigne un élément à toucher, en se posant au-dessus de lui (la pointe en bas) et en pulsant vers lui.
// PointAt la montre et verrouille les entrées sur la cible (InputFocus), Hide la cache et les libère ; elle disparaît quand la cible est touchée.
using UnityEngine;

namespace Project.UI
{
    public class Hand : MonoBehaviour
    {
        [SerializeField] float amplitude = 10f;
        [SerializeField] float speed = 5f;

        RectTransform target;

        public void PointAt(RectTransform value)
        {
            target = value;
            InputFocus.Lock(value);
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            target = null;
            InputFocus.Release();
            gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            if (target == null)
            {
                return;
            }
            if (!InputFocus.Locked)
            {
                Hide();
                return;
            }
            var corners = new Vector3[4];
            target.GetWorldCorners(corners);
            var top = (corners[1] + corners[2]) / 2f;
            var bob = Mathf.Abs(Mathf.Sin(Time.unscaledTime * speed)) * amplitude * transform.lossyScale.x;
            transform.position = top + Vector3.up * (amplitude * transform.lossyScale.x - bob);
        }
    }
}
