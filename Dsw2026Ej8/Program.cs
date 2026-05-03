namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // PROBLEMA 1
             ProductHelper p1 = new ProductHelper();
             Console.WriteLine(p1.ObtenerEtiquetaProducto(53464, "Producto peligroso", 105m));

            //PROBLEMA 2
            Problema2 p2 = new Problema2();
            Console.WriteLine(p2.CrearResumenVenta(57971, "producto inflamable", -100, 15.5m));


        }
    }
}
