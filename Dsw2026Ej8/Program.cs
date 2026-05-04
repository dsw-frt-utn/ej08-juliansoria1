namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // PROBLEMA 1
            Console.WriteLine("Problema 1");
            ProductHelper p1 = new ProductHelper();
             Console.WriteLine(p1.ObtenerEtiquetaProducto(53464, "Producto peligroso", 105m));
             Console.WriteLine(" ");

            //PROBLEMA 2
            Console.WriteLine("Problema 2");
            Problema2 p2 = new Problema2();
            Console.WriteLine(p2.CrearResumenVenta(57971, "producto inflamable", -100, 15.5m));
            Console.WriteLine(" ");

            //Problema 3
            Console.WriteLine("Problema 3");
            Product miProduct = new Product();
            miProduct.DescriptionProduct = "Nueva Descripcion";

            Problema3 p3 = new Problema3();

            string resultadop3 = p3.CompararCopias(5, miProduct);
            Console.WriteLine(resultadop3);
            Console.WriteLine(" ");

            //Problema 4
            Console.WriteLine("Problema 4");
            Problema4 p4 = new Problema4();
            Console.WriteLine(p4.CalcularPromedio(8,null,9));
            Console.WriteLine(" ");

            //Problema 5
            Console.WriteLine("Problema 5");
            Problema5 problema5 = new Problema5();

            Sale ventaMinorista = new RetailSale { Amount = 1000m };
            Sale ventaMayorista = new WholesaleSale { Amount = 1000m };

            decimal totalMinorista = problema5.ObtenerImporteFinal(ventaMinorista);
            decimal totalMayorista = problema5.ObtenerImporteFinal(ventaMayorista);

            Console.WriteLine($"Total sin descuento: {totalMinorista:C}"); 
            Console.WriteLine($"Total 10% descuento: {totalMayorista:C}");
            Console.WriteLine(" ");

            //Problema 6
            Console.WriteLine("Problema 6");

            Problema6 p6 = new Problema6();
            
            string pruebaNormal = p6.NormalizarCodigoProducto(" ab 123 x ");
            Console.WriteLine($"Prueba Normal: '{pruebaNormal}'"); 
           
            string pruebaNull = p6.NormalizarCodigoProducto(null);
            Console.WriteLine($"Prueba Null: '{pruebaNull}'"); 

        }
    }
}
