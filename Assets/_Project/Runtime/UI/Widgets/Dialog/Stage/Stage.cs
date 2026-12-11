// La scène des avatars : trois emplacements fixes (gauche, centre, droite) où l'on place des personnages par leur nom.
// Present dit qui est où ; Apply donne la réplique à l'avatar qui parle et assombrit les autres, ou les cache si la scène alterne.
using System;
using Project.Sheets;
using UnityEngine;

namespace Project.UI
{
    [Serializable]
    public class CastMember
    {
        public string name;
        public Sprite sprite;
        public Sprite portrait;
    }

    public class Stage : MonoBehaviour
    {
        [SerializeField] Avatar[] slots;
        [SerializeField] CastMember[] cast;

        bool alternate;

        public void Present(
            string left,
            string center,
            string right,
            bool alternating)
        {
            alternate = alternating;
            Place(slots[0], left);
            Place(slots[1], center);
            Place(slots[2], right);
        }

        public void Apply(DialogLine line)
        {
            foreach (var slot in slots)
            {
                if (slot.Character != "")
                {
                    slot.Apply(line, alternate);
                }
            }
        }

        public Sprite Portrait(string character)
        {
            var member = Member(character);
            if (member == null)
            {
                return null;
            }
            return member.portrait != null ? member.portrait : member.sprite;
        }

        void Place(Avatar slot, string character)
        {
            if (string.IsNullOrEmpty(character))
            {
                slot.Clear();
                return;
            }
            var member = Member(character);
            slot.Set(character, member == null ? null : member.sprite);
        }

        CastMember Member(string character)
        {
            foreach (var member in cast)
            {
                if (string.Equals(
                    member.name,
                    character,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return member;
                }
            }
            return null;
        }
    }
}
