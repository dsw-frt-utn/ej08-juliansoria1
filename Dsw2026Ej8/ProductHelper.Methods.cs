using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal partial class ProductHelper
    {
        // Metodo para obtener la etiqueta del producto 
        public string ObtenerEtiquetaProducto(long code, string description, decimal price) 
        {
            return string.Format(FormatoEtiqueta, code, description, price);
        }
    }
}
