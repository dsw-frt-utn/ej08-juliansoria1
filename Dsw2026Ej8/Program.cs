namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // PROBLEMA 1
             ProductHelper p1 = new ProductHelper();
             Console.WriteLine(p1.ObtenerEtiquetaProducto(53464, "Producto peligroso", 105m));
             Console.WriteLine(" ");
            
            //PROBLEMA 2
            Problema2 p2 = new Problema2();
            Console.WriteLine(p2.CrearResumenVenta(57971, "producto inflamable", -100, 15.5m));
            Console.WriteLine(" ");
            
            //Problema 3
            Product miProduct = new Product();
            miProduct.DescriptionProduct = "Nueva Descripcion";

            Problema3 p3 = new Problema3();

            string resultadop3 = p3.CompararCopias(5, miProduct);
            Console.WriteLine(resultadop3);
            Console.WriteLine(" ");

            //Problema 4
            Problema4 p4 = new Problema4();
            Console.WriteLine(p4.CalcularPromedio(8,null,9));

            
        }
    }
}
