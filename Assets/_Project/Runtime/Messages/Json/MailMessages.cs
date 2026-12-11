// Messages JSON de la messagerie : les noms des champs suivent ceux du serveur.
using System;

namespace Project.Messages.Json
{
    [Serializable]
    public class MailReward
    {
        public int coins;
        public int gems;
        public int boxes;
    }

    [Serializable]
    public class MailMessage
    {
        public int id;
        public string kind;
        public string sender;
        public MailReward reward;
        public long created_at;
        public bool claimed;
    }

    [Serializable]
    public class InboxReply
    {
        public MailMessage[] messages;
    }

    [Serializable]
    public class MailClaim
    {
        public int id;
    }

    [Serializable]
    public class MailClaimReply
    {
        public MailMessage message;
        public Project.Save.SaveState save;
    }
}
