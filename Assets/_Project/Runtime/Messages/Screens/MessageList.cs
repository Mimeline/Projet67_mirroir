// La liste des messages : une ligne par message, copiée du modèle, qui ouvre son détail.
using Project.Messages;
using Project.Messages.Json;
using Project.Sheets;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Messages.Screens
{
    public class MessageList : MonoBehaviour
    {
        [SerializeField] Transform content;
        [SerializeField] Button template;
        [SerializeField] GameObject empty;

        void OnEnable()
        {
            Inbox.Changed += Rebuild;
            Rebuild();
        }

        void OnDisable()
        {
            Inbox.Changed -= Rebuild;
        }

        void Rebuild()
        {
            for (var index = content.childCount - 1; index >= 0; index--)
            {
                var child = content.GetChild(index).gameObject;
                if (child != template.gameObject)
                {
                    Destroy(child);
                }
            }
            empty.SetActive(Inbox.Messages.Length == 0);
            for (var index = 0; index < Inbox.Messages.Length; index++)
            {
                Add(Inbox.Messages[index], index);
            }
        }

        void Add(MailMessage message, int index)
        {
            var row = Instantiate(template, content);
            row.name = "Row " + index;
            row.gameObject.SetActive(true);
            var labels = row.GetComponentsInChildren<Text>(true);
            labels[0].text = MessageTexts.Title(message);
            labels[1].text = message.sender;
            labels[1].fontStyle = message.claimed ? FontStyle.Normal : FontStyle.Bold;
            row.onClick.AddListener(() => Open(message));
        }

        static void Open(MailMessage message)
        {
            Inbox.Selected = message;
            ScreenRouter.Instance.Open("message");
        }
    }
}
