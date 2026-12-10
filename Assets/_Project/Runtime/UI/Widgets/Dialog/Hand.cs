// Main du dialogue : désigne un élément à toucher, en se posant au-dessus de lui (la pointe en bas) et en pulsant vers lui.
// PointAt la montre sur une cible, PointAtEach sur les enfants d'un élément l'un après l'autre ; elle verrouille les entrées sur la cible (InputFocus).
// Quand la cible est touchée elle passe à la suivante, puis disparaît ; Hide la cache et libère les entrées.
using System.Collections.Generic;
using UnityEngine;

namespace Project.UI
{
    public class Hand : MonoBehaviour
    {
        [SerializeField] float amplitude = 10f;
        [SerializeField] float speed = 5f;

        readonly Queue<RectTransform> pending = new Queue<RectTransform>();
        RectTransform target;

        public void PointAt(RectTransform value)
        {
            pending.Clear();
            pending.Enqueue(value);
            Next();
        }

        public void PointAtEach(RectTransform parent)
        {
            pending.Clear();
            foreach (RectTransform child in parent)
            {
                pending.Enqueue(child);
            }
            Next();
        }

        public void Hide()
        {
            pending.Clear();
            target = null;
            InputFocus.Release();
            gameObject.SetActive(false);
        }

        void Next()
        {
            if (pending.Count == 0)
            {
                Hide();
                return;
            }
            target = pending.Dequeue();
            InputFocus.Lock(target);
            gameObject.SetActive(true);
        }

        void LateUpdate()
        {
            if (target == null)
            {
                return;
            }
            if (!InputFocus.Locked)
            {
                Next();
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
