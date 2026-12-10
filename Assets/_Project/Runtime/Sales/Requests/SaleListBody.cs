// Corps de POST /sales/list : la voiture mise en vente et son prix.
using System;

namespace Project.Sales.Requests
{
    [Serializable]
    public class SaleListBody
    {
        public string car;
        public int price;
    }
}
