using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal partial class ProductHelper
    {
        //Encapsulamiento de las propiedades del producto
        public long Code { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }

        public ProductHelper(long code, string description, decimal price)
        {
            Code = code;
            Description = description;
            Price = price;
        }

        // Constante requerida en las condiciones, este da formato a la etiqueta del producto
        internal const string FormatoEtiqueta = "[{0}] {1} - {2:C}";
    }
}
