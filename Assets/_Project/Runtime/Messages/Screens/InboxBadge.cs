// Pastille du nombre de messages non récupérés : cachée quand il n'y en a pas.
using Project.Mailbox;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Mailbox
{
    public class InboxBadge : MonoBehaviour
    {
        [SerializeField] GameObject badge;
        [SerializeField] Text label;

        void OnEnable()
        {
            Inbox.Changed += Apply;
            Apply();
        }

        void OnDisable()
        {
            Inbox.Changed -= Apply;
        }

        void Apply()
        {
            var unread = Inbox.Unread;
            badge.SetActive(unread > 0);
            label.text = unread.ToString();
        }
    }
}
