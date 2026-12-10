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

        void OnEnable()
        {
            RoomPager.Changed += OnRoom;
            ScreenRouter.Changed += OnScreen;
            DialogContext.Changed += Refresh;
        }

        void OnDisable()
        {
            RoomPager.Changed -= OnRoom;
            ScreenRouter.Changed -= OnScreen;
            DialogContext.Changed -= Refresh;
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

        void Refresh()
        {
            var place = string.IsNullOrEmpty(screen) ? "room:" + room : screen;
            var rule = DialogRule.Find(rules, place);
            var situation = rule == null ? "" : rule.SituationFor(DialogContext.Current);
            if (string.IsNullOrEmpty(situation))
            {
                dialog.Hide();
                stage.Present("", "", "", false);
                hand.Hide();
                return;
            }
            rule.PlaceOn(dialog.Use(rule.bubble).Rect);
            stage.Present(rule.left, rule.center, rule.right, rule.alternate);
            var target = string.IsNullOrEmpty(rule.handTarget) ? null : transform.parent.Find(rule.handTarget);
            if (target == null)
            {
                hand.Hide();
            }
            else if (rule.handEach)
            {
                hand.PointAtEach((RectTransform)target);
            }
            else
            {
                hand.PointAt((RectTransform)target);
            }
            dialog.Say(situation);
        }
    }
}
