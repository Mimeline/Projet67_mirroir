// Possessions du joueur sur le serveur : garage et items.
using UnityEngine;

namespace Project.Network
{
    public static class Game
    {
        public static Awaitable<Garage> Garage() => Api.Get<Garage>("/garage");

        public static Awaitable<Inventory> Inventory() => Api.Get<Inventory>("/items");
    }
}
