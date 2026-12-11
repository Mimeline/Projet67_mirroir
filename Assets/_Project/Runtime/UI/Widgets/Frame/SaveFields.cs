// Les nombres de la sauvegarde qu'un SaveLabel sait afficher.
using Project.Save;

namespace Project.UI
{
    public enum SaveField
    {
        Coins,
        Gems,
        Level,
        BoxesOpened,
        CarsSold,
        RepairsDone
    }

    public static class SaveFields
    {
        public static int Read(SaveData data, SaveField field)
        {
            switch (field)
            {
                case SaveField.Coins:
                    return data.coins;
                case SaveField.Gems:
                    return data.gems;
                case SaveField.Level:
                    return data.level;
                case SaveField.BoxesOpened:
                    return data.stats.boxes_opened;
                case SaveField.CarsSold:
                    return data.stats.cars_sold;
                default:
                    return data.stats.repairs_done;
            }
        }
    }
}
