// Réponse de POST /boxes/open : ce qui reste dans la réserve et la sauvegarde modifiée.
using System;
using Project.Save;

namespace Project.Boxes
{
    [Serializable]
    public class StockReply
    {
        public int boxes;
        public SaveState save;
    }
}
