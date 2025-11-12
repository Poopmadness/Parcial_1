using System;
using System.Collections.Generic;

class Producto
{
    public string Codigo { get; set; }
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
}

class Program
{
    static void Main()
    {
        List<Producto> inventario = new List<Producto>(); // Lista para guardar los productos
        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("\n=== MENÚ INVENTARIO ELECTROPLUS ===");
            Console.WriteLine("1. Agregar producto");
            Console.WriteLine("2. Listar productos");
            Console.WriteLine("3. Buscar producto por código");
            Console.WriteLine("4. Mostrar productos con cantidad = 0");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();
            Console.WriteLine();

            switch (opcion)
            {
                case "1":
                    AgregarProducto(inventario);
                    break;
                case "2":
                    ListarProductos(inventario);
                    break;
                case "3":
                    BuscarPorCodigo(inventario);
                    break;
                case "4":
                    MostrarSinStock(inventario);
                    break;
                case "5":
                    continuar = false;
                    break;
                default:
                    Console.WriteLine("Opción inválida. Intente de nuevo.");
                    break;
            }
        }
    }

    // Método para agregar un producto con validación de datos
    static void AgregarProducto(List<Producto> inventario)
    {
        Producto p = new Producto();

        Console.Write("Ingrese código: ");
        p.Codigo = Console.ReadLine();

        Console.Write("Ingrese nombre: ");
        p.Nombre = Console.ReadLine();

        try
        {
            Console.Write("Ingrese precio: ");
            p.Precio = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Ingrese cantidad: ");
            p.Cantidad = Convert.ToInt32(Console.ReadLine());

            inventario.Add(p);
            Console.WriteLine("Producto agregado correctamente.");
        }
        catch
        {
            Console.WriteLine("El precio o la cantidad no son válidos. Intente nuevamente.");
        }
    }

    // Muestra todos los productos registrados
    static void ListarProductos(List<Producto> inventario)
    {
        Console.WriteLine("Código | Nombre | Precio | Cantidad");
        foreach (var p in inventario)
        {
            Console.WriteLine($"{p.Codigo} | {p.Nombre} | {p.Precio:C} | {p.Cantidad}");
        }
    }

    // Busca producto por código
    static void BuscarPorCodigo(List<Producto> inventario)
    {
        Console.Write("Ingrese el código del producto: ");
        string codigo = Console.ReadLine();

        var producto = inventario.Find(p => p.Codigo == codigo);

        if (producto != null)
        {
            Console.WriteLine($"{producto.Codigo} | {producto.Nombre} | {producto.Precio:C} | {producto.Cantidad}");
        }
        else
        {
            Console.WriteLine("Producto no encontrado.");
        }
    }

    // Muestra solo productos con cantidad = 0
    static void MostrarSinStock(List<Producto> inventario)
    {
        Console.WriteLine("Productos sin stock:");
        foreach (var p in inventario)
        {
            if (p.Cantidad == 0)
                Console.WriteLine($"{p.Codigo} | {p.Nombre} | {p.Precio:C} | {p.Cantidad}");
        }
    }
}