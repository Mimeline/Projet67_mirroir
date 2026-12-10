// Main du dialogue : désigne un élément à toucher, en se posant au-dessus de lui (la pointe en bas) et en pulsant vers lui.
// PointAt la montre sur des cibles, l'une après l'autre ; elle se dessine au-dessus de tout et verrouille les entrées sur la cible (InputFocus).
// Quand la cible est touchée elle passe à la suivante, puis disparaît ; Finished signale que la dernière a été touchée, même si le toucher change aussitôt de lieu et fait cacher la main ; Hide la cache et libère les entrées.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class Hand : MonoBehaviour
    {
        [SerializeField] float amplitude = 10f;
        [SerializeField] float speed = 5f;

        public static event System.Action Finished;

        public bool Holding
        {
            get { return holding; }
        }

        readonly Queue<RectTransform> pending = new Queue<RectTransform>();
        RectTransform target;
        bool holding;

        void Awake()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.overrideSorting = true;
            canvas.sortingOrder = 100;
            foreach (var graphic in GetComponentsInChildren<Graphic>(true))
            {
                graphic.raycastTarget = false;
            }
        }

        public void PointAt(RectTransform[] targets)
        {
            pending.Clear();
            foreach (var value in targets)
            {
                pending.Enqueue(value);
            }
            Next(false);
        }

        public void Hide()
        {
            var touched = target != null && pending.Count == 0 && InputFocus.Pressing;
            Stop();
            if (touched)
            {
                Finished?.Invoke();
            }
        }

        void Stop()
        {
            pending.Clear();
            target = null;
            holding = false;
            InputFocus.Release();
            gameObject.SetActive(false);
        }

        void Lost()
        {
            if (InputFocus.Pressed)
            {
                Next(true);
                return;
            }
            Stop();
            DialogRules.Set(DialogRules.Remote);
        }

        void Next(bool touched)
        {
            if (pending.Count == 0)
            {
                Stop();
                if (touched)
                {
                    Finished?.Invoke();
                }
                return;
            }
            target = pending.Dequeue();
            holding = true;
            InputFocus.Lock(target);
            gameObject.SetActive(true);
        }

        void LateUpdate()
        {
            if (!holding)
            {
                return;
            }
            if (target == null)
            {
                Lost();
                return;
            }
            if (!InputFocus.Locked)
            {
                Next(true);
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
