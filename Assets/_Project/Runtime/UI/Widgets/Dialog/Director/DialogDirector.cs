// Régisseur de la bulle unique de la scène : selon la pièce ou l'écran ouvert et le contexte du dialogue, joue la bonne réplique à la bonne place.
// Sans règle pour le lieu, la bulle se cache.
using UnityEngine;

namespace Project.UI
{
    public class DialogDirector : MonoBehaviour
    {
        [SerializeField] Dialog dialog;
        [SerializeField] Stage stage;
        [SerializeField] Hand hand;
        [SerializeField] DialogRule[] rules;

        int room = -1;
        string screen;
        DialogRule current;
        float nextRetry;

        void OnEnable()
        {
            RoomPager.Changed += OnRoom;
            ScreenRouter.Changed += OnScreen;
            DialogContext.Changed += Refresh;
            DialogRules.Changed += Refresh;
        }

        void OnDisable()
        {
            RoomPager.Changed -= OnRoom;
            ScreenRouter.Changed -= OnScreen;
            DialogContext.Changed -= Refresh;
            DialogRules.Changed -= Refresh;
        }

        void OnRoom(int index)
        {
            room = index;
            Refresh();
        }

        void OnScreen(string screenName)
        {
            screen = screenName;
            Refresh();
        }

        void Update()
        {
            if (current == null || hand.Holding || Time.unscaledTime < nextRetry || !current.WantsHand(DialogContext.Current))
            {
                return;
            }
            nextRetry = Time.unscaledTime + 0.3f;
            hand.PointAt(current.Targets(transform.parent, DialogContext.Current));
        }

        void Refresh()
        {
            var place = string.IsNullOrEmpty(screen) ? "room:" + room : screen;
            var rule = DialogRule.Find(DialogRules.Remote, place) ?? DialogRule.Find(rules, place);
            var situation = rule == null ? "" : rule.SituationFor(DialogContext.Current);
            current = string.IsNullOrEmpty(situation) ? null : rule;
            if (string.IsNullOrEmpty(situation))
            {
                dialog.Hide();
                stage.Present("", "", "", false);
                hand.Hide();
                return;
            }
            var targets = rule.Targets(transform.parent, DialogContext.Current);
            if (rule.auto)
            {
                DialogAuto.Place(rule, targets, (RectTransform)transform.parent);
            }
            rule.PlaceOn(dialog.Use(rule.bubble).Rect);
            stage.Present(rule.left, rule.center, rule.right, rule.alternate);
            hand.PointAt(targets);
            dialog.Say(situation, null, rule.auto && rule.bubble == BubbleKind.Speech);
        }
    }
}
