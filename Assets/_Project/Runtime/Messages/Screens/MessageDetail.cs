// Le détail d'un message : expéditeur, texte, récompense ; la récompense se récupère à l'ouverture.
// Récupérer des box ouvre l'écran des cartons.
using Project.Boxes;
using Project.Boxes.Opening.Screens;
using Project.Events.Steps;
using Project.Messages.Json;
using Project.UI;
using Project.UI.Loading;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Messages.Screens
{
    public class MessageDetail : MonoBehaviour
    {
        public const string ScreenName = "message";

        [SerializeField] Text sender;
        [SerializeField] Text body;
        [SerializeField] Text reward;
        [SerializeField] Button claim;
        [SerializeField] GameObject error;

        void OnEnable()
        {
            claim.onClick.AddListener(Claim);
            Apply();
            var message = Inbox.Selected;
            if (message != null && !message.claimed)
            {
                Claim();
            }
        }

        void OnDisable()
        {
            claim.onClick.RemoveListener(Claim);
        }

        void Apply()
        {
            var message = Inbox.Selected;
            if (message == null)
            {
                return;
            }
            sender.text = message.sender;
            body.text = MessageTexts.Body(message);
            reward.text = MessageTexts.Reward(message.reward);
            claim.interactable = !message.claimed;
        }

        async void Claim()
        {
            var message = Inbox.Selected;
            if (message == null || message.claimed)
            {
                return;
            }
            var failure = await ActionRun.Run(
                EventGate.Watch(Inbox.Claim(message)),
                claim,
                null,
                error);
            if (failure != null)
            {
                return;
            }
            claim.interactable = false;
            if (message.reward == null || message.reward.boxes <= 0)
            {
                return;
            }
            Stock.Begin();
            if (Stock.Opening)
            {
                ScreenRouter.Instance.Open(BoxScreen.ScreenName);
            }
        }
    }
}
