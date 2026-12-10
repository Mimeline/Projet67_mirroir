// La boîte du joueur : lue sur le serveur, rafraîchie quand la sauvegarde ou le tuto change.
// Dans l'éditeur, pas de serveur : le cadeau du tuto apparaît à l'étape gift, comme le fait le serveur.
using System;
using Project.Network;
using Project.Save;
using Project.Tuto;
using UnityEngine;

namespace Project.Mailbox
{
    public static class Inbox
    {
        static bool claimedLocally;

        public static MailMessage[] Messages { get; private set; } = new MailMessage[0];

        public static MailMessage Selected { get; set; }

        public static event Action Changed;

        public static int Unread
        {
            get
            {
                var count = 0;
                foreach (var message in Messages)
                {
                    count += message.claimed ? 0 : 1;
                }
                return count;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            claimedLocally = false;
            Messages = new MailMessage[0];
            Selected = null;
            SaveSync.Changed -= OnChange;
            SaveSync.Changed += OnChange;
            TutoSteps.Changed -= Refresh;
            TutoSteps.Changed += Refresh;
            Refresh();
        }

        static void OnChange(SaveState state)
        {
            Refresh();
        }

        public static async void Refresh()
        {
            if (TutoSteps.UsesSave)
            {
                try
                {
                    Messages = (await Api.Get<InboxReply>("/messages")).messages;
                }
                catch (ApiException error)
                {
                    Debug.LogWarning("Messagerie indisponible (" + error.Code + ")");
                    return;
                }
            }
            else
            {
                Messages = LocalMessages();
            }
            Changed?.Invoke();
        }

        public static async Awaitable Claim(MailMessage message)
        {
            if (!TutoSteps.UsesSave)
            {
                claimedLocally = true;
                Refresh();
                return;
            }
            try
            {
                var reply = await Api.Post<MailClaimReply>("/messages/claim", new MailClaim
                {
                    id = message.id
                });
                SaveSync.Apply(reply.save);
            }
            catch (ApiException error)
            {
                Debug.LogWarning("Message : récupération refusée (" + error.Code + ")");
            }
        }

        static MailMessage[] LocalMessages()
        {
            var step = TutoSteps.Current;
            if (step != TutoSteps.Gift && step != TutoSteps.Done)
            {
                return new MailMessage[0];
            }
            return new[]
            {
                new MailMessage
                {
                    id = 1,
                    kind = "tuto_gift",
                    sender = "Frank",
                    reward = new MailReward
                    {
                        boxes = 3
                    },
                    claimed = claimedLocally
                }
            };
        }
    }
}
