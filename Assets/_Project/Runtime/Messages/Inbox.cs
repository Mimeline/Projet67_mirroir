// La boîte du joueur : lue sur le serveur, rafraîchie quand la sauvegarde ou le tuto change.
// Claim rend le code d'erreur du serveur (null si la récupération a réussi).
using System;
using Project.Messages.Json;
using Project.Network;
using Project.Save;
using Project.Events;
using UnityEngine;

namespace Project.Messages
{
    public static class Inbox
    {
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
            Messages = new MailMessage[0];
            Selected = null;
            SaveSync.Changed -= OnChange;
            SaveSync.Changed += OnChange;
            EventSteps.Changed -= Refresh;
            EventSteps.Changed += Refresh;
        }

        static void OnChange(SaveState state)
        {
            Refresh();
        }

        public static async void Refresh()
        {
            if (!Session.HasToken)
            {
                return;
            }
            try
            {
                Messages = (await Api.Get<InboxReply>("/messages")).messages;
            }
            catch (ApiException error)
            {
                Debug.LogWarning("Messagerie indisponible (" + error.Code + ")");
                return;
            }
            Changed?.Invoke();
        }

        public static async Awaitable<string> Claim(MailMessage message)
        {
            try
            {
                var reply = await Api.Post<MailClaimReply>("/messages/claim", new MailClaim
                {
                    id = message.id
                });
                SaveSync.Apply(reply.save);
                return null;
            }
            catch (ApiException error)
            {
                Debug.LogWarning("Message : récupération refusée (" + error.Code + ")");
                return error.Code;
            }
        }
    }
}
