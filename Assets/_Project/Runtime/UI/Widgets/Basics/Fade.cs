// Fondu avec léger zoom d'un objet à CanvasGroup : Set(true) l'affiche, Set(false) le cache.
using UnityEngine;

namespace Project.UI
{
    public class Fade : MonoBehaviour
    {
        [SerializeField] CanvasGroup group;
        [SerializeField] bool visible = true;
        [SerializeField] float duration = 0.25f;
        [SerializeField] float hiddenScale = 0.9f;

        float progress;

        void Awake()
        {
            progress = visible ? 1f : 0f;
            Apply();
        }

        public void Set(bool value)
        {
            visible = value;
        }

        void Update()
        {
            progress = Mathf.MoveTowards(
                progress,
                visible ? 1f : 0f,
                Time.unscaledDeltaTime / duration);
            Apply();
        }

        void Apply()
        {
            group.alpha = progress;
            group.blocksRaycasts = false;
            transform.localScale = Vector3.one * Mathf.Lerp(
                hiddenScale,
                1f,
                progress);
        }
    }
}
