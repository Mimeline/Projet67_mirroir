// Les textes d'un message : titre et corps cherchés dans le Sheet (onglet Dialogs, situation msg_<type>), récompense composée des montants.
using System.Collections.Generic;
using Project.Messages.Json;
using Project.Sheets;

namespace Project.Messages
{
    public static class MessageTexts
    {
        public static string Title(MailMessage message)
        {
            return Dialogs.Find(
                "msg_" + message.kind,
                "title",
                out var line) ? line.text : message.kind;
        }

        public static string Body(MailMessage message)
        {
            return Dialogs.Find(
                "msg_" + message.kind,
                "body",
                out var line) ? line.text : "";
        }

        public static string Reward(MailReward reward)
        {
            var parts = new List<string>();
            Add(
                parts,
                reward.boxes,
                "box");
            Add(
                parts,
                reward.coins,
                "coins");
            Add(
                parts,
                reward.gems,
                "gems");
            return string.Join(", ", parts);
        }

        static void Add(
            List<string> parts,
            int amount,
            string unit)
        {
            if (amount > 0)
            {
                parts.Add(amount + " " + unit);
            }
        }
    }
}
