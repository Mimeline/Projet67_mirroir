// Corps de POST /sales/accept : la voiture dont on accepte l'offre, et l'acheteur de cette offre.
using System;

namespace Project.Sales.Requests
{
    [Serializable]
    public class SaleAcceptBody
    {
        public string car;
        public string buyer;
    }
}
