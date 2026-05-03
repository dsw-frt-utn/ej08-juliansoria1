namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProductHelper p1 = new ProductHelper(53464,"Producto peligroso",105m);
            Console.WriteLine(p1.ObtenerEtiquetaProducto(p1.Code, p1.Description, p1.Price));
        }
    }
}
