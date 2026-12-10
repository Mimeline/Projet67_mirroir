// Le détail d'un message : expéditeur, texte, récompense et bouton pour la récupérer.
// Récupérer des box ouvre l'écran des cartons.
using Project.Boxes;
using Project.Network;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Mailbox
{
    public class MessageDetail : MonoBehaviour
    {
        [SerializeField] Text sender;
        [SerializeField] Text body;
        [SerializeField] Text reward;
        [SerializeField] Button claim;

        void OnEnable()
        {
            claim.onClick.AddListener(Claim);
            Apply();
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
            await Inbox.Claim(message);
            Stock.Begin();
            if (Stock.Opening)
            {
                ScreenRouter.Instance.Open("box");
            }
        }
    }
}
