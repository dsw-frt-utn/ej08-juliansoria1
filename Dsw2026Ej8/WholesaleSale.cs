using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class WholesaleSale : Sale
    {
        public override decimal CalculateTotal()
        {
            // Aplica un 10% de descuento
            return Amount * 0.90m;
        }
    }
}
