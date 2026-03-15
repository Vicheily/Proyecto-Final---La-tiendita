using System;

namespace Inventario
{
    class Program
    {
        // ------------ Arreglos ------------------
        static string[] nombres = new string[50];
        static double[] precios = new double[50];
        static int[] stock = new int[50];
        static int total = 0;

        
        static void Main(string[] args)
        {
            Console.WriteLine("===========================================");
            Console.WriteLine("       LA TIENDITA DE VICHEILY            ");
            Console.WriteLine("===========================================");
            Console.WriteLine();
            Console.WriteLine("------- ¿Quiénes somos? ----------------");
            Console.WriteLine("Una aplicación de consola en C# que permite");
            Console.WriteLine("gestionar productos, controlar el stock");
            Console.WriteLine("y generar facturas de venta.");
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine();

            bool salir = false;

            while (!salir)
            {
                MostrarMenu();
                string opcion = Console.ReadLine()!;

                switch (opcion)
                {
                    case "1": RegistrarProducto(); break;
                    case "2": ListarProductos(); break;
                    case "3": ActualizarStock(); break;
                    case "4": EliminarProducto(); break;
                    case "5": GenerarFactura(); break;
                    case "6": salir = true; Console.WriteLine("¡Regrese pronto!"); break;
                    default: Console.WriteLine("Esta opción es invalida. Intenta de nuevo."); break;
                }
            }
        }

        // --- Mostrar menú ---
        static void MostrarMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===========================================");
            Console.WriteLine("                  MENU                     ");
            Console.WriteLine("===========================================");
            Console.WriteLine("  1. Registrar producto");
            Console.WriteLine("  2. Lista de productos");
            Console.WriteLine("  3. Actualizar stock");
            Console.WriteLine("  4. Eliminar producto");
            Console.WriteLine("  5. Generar factura");
            Console.WriteLine("  6. Salir");
            Console.WriteLine("-----------------------------------------------");
            Console.Write("  Seleccione una opcion del menu: ");
        }

        // --- Registrar producto ---
        static void RegistrarProducto()
        {
            Console.WriteLine();
            Console.WriteLine("------------- Registrar Producto -----------");

            Console.Write("  Nombre del producto : ");
            string nombre = Console.ReadLine()!;

            Console.Write("  Precio : ");
            double precio = double.Parse(Console.ReadLine()!);
            if (precio <= 0)
            {
                Console.WriteLine("  El precio debe ser mayor a 0.");
                return;
            }

            Console.Write("  Cantidad en stock : ");
            int cantidad = int.Parse(Console.ReadLine()!);
            if (cantidad < 0)
            {
                Console.WriteLine("  La cantidad no puede ser negativa.");
                return;
            }

            nombres[total] = nombre;
            precios[total] = precio;
            stock[total] = cantidad;
            total++;

            Console.WriteLine("  Este producto fue registrado con exito!");
        }

        // ----------------- Lista de productos -----------------------
        static void ListarProductos()
        {
            Console.WriteLine();
            Console.WriteLine("--------------- Lista de Productos -------------");

            if (total == 0)
            {
                Console.WriteLine("  No hay productos registrados.");
            }
            else
            {
                Console.WriteLine("  #   Nombre          Precio    Stock");
                Console.WriteLine("  ------------------------------------");

                for (int i = 0; i < total; i++)
                {
                    Console.WriteLine($"  {i + 1}   {nombres[i],-15} ${precios[i],7:F2}   {stock[i]}");
                }
            }

            Console.WriteLine();
            Console.Write("  Presiona Enter para volver al menu principal...");
            Console.ReadLine();
        }

        // --- Actualizar stock ---
        static void ActualizarStock()
        {
            Console.WriteLine();
            Console.WriteLine("------------------- Actualizar Stock -----------------");

            if (total == 0)
            {
                Console.WriteLine("  No hay productos registrados.");
            }
            else
            {
                Console.WriteLine("  #   Nombre          Stock actual");
                Console.WriteLine("  --------------------------------");

                for (int i = 0; i < total; i++)
                {
                    Console.WriteLine($"  {i + 1}   {nombres[i],-15} {stock[i]}");
                }

                Console.WriteLine();
                Console.Write("  Numero del producto a actualizar: ");
                int num = int.Parse(Console.ReadLine()!);

                if (num < 1 || num > total)
                {
                    Console.WriteLine("  Numero invalido.");
                }
                else
                {
                    int posicion = num - 1;
                    Console.WriteLine($"  Producto     : {nombres[posicion]}");
                    Console.WriteLine($"  Stock actual : {stock[posicion]}");
                    Console.Write("  Nuevo stock  : ");
                    int nuevoStock = int.Parse(Console.ReadLine()!);
                    if (nuevoStock < 0)
                    {
                        Console.WriteLine("  El stock no puede ser negativo.");
                    }
                    else
                    {
                        stock[posicion] = nuevoStock;
                        Console.WriteLine("  Stock actualizado con exito!");
                    }
                }
            }

            Console.WriteLine();
            Console.Write("  Presiona Enter para volver al menu principal...");
            Console.ReadLine();
        }

        // ------------------------- Eliminar producto -----------------------
        static void EliminarProducto()
        {
            Console.WriteLine();
            Console.WriteLine("----------------- Eliminar Producto ---------------");

            if (total == 0)
            {
                Console.WriteLine("  No hay productos registrados.");
            }
            else
            {
                Console.WriteLine("  #   Nombre          Precio    Stock");
                Console.WriteLine("  ------------------------------------");

                for (int i = 0; i < total; i++)
                {
                    Console.WriteLine($"  {i + 1}   {nombres[i],-15} ${precios[i],7:F2}   {stock[i]}");
                }

                Console.WriteLine();
                Console.Write("  Numero del producto a eliminar: ");
                int num = int.Parse(Console.ReadLine()!);

                if (num < 1 || num > total)
                {
                    Console.WriteLine("  Numero invalido.");
                }
                else
                {
                    int posicion = num - 1;
                    Console.Write("  ¿Esta seguro de eliminar este producto? si / no: ");
                    string conf = Console.ReadLine()!;

                    if (conf == "si")
                    {
                        for (int i = posicion; i < total - 1; i++)
                        {
                            nombres[i] = nombres[i + 1];
                            precios[i] = precios[i + 1];
                            stock[i] = stock[i + 1];
                        }
                        total--;
                        Console.WriteLine("  Producto eliminado con exito!");
                    }
                    else
                    {
                        Console.WriteLine(" Cancelada.");
                    }
                }
            }

            Console.WriteLine();
            Console.Write("  Presiona Enter para volver al menu principal...");
            Console.ReadLine();
        }

        // --- Generar factura ---
        static void GenerarFactura()
        {
            Console.WriteLine();
            Console.WriteLine("-------------- Generar Factura ----------------");

            if (total == 0)
            {
                Console.WriteLine("  No hay productos registrados.");
            }
            else
            {
                Console.WriteLine("  #   Nombre          Precio    Stock");
                Console.WriteLine("  ------------------------------------");

                for (int i = 0; i < total; i++)
                {
                    Console.WriteLine($"  {i + 1}   {nombres[i],-15} ${precios[i],7:F2}   {stock[i]}");
                }

                Console.Write("\n  Seleccione el numero del producto que desea generar la factura: ");
                int num = int.Parse(Console.ReadLine()!);

                if (num < 1 || num > total)
                {
                    Console.WriteLine("  Numero invalido.");
                }
                else
                {
                    int posicion = num - 1;

                    if (stock[posicion] == 0)
                    {
                        Console.WriteLine("  Este producto no tiene stock disponible.");
                    }
                    else
                    {
                        Console.Write("  Cantidad a comprar: ");
                        int cantidad = int.Parse(Console.ReadLine()!);

                        if (cantidad > stock[posicion])
                        {
                            Console.WriteLine($"  Stock insuficiente. Solo hay {stock[posicion]} unidades.");
                        }
                        else
                        {
                            double totalPagar = cantidad * precios[posicion];
                            stock[posicion] -= cantidad;

                            Console.WriteLine();
                            Console.WriteLine("  --------------- FACTURA --------------");
                            Console.WriteLine($"  Fecha     : {DateTime.Now:dd/MM/yyyy  HH:mm}");
                            Console.WriteLine($"  Producto  : {nombres[posicion]}");
                            Console.WriteLine($"  Cantidad  : {cantidad}");
                            Console.WriteLine($"  Precio    : ${precios[posicion]:F2}");
                            Console.WriteLine($"  Total     : ${totalPagar:F2}");
                            Console.WriteLine("-----------------------------------------------");
                            Console.WriteLine("  Gracias por su compra!");
                        }
                    }
                }
            }
            Console.WriteLine();
            Console.Write("  Presiona Enter para volver al menu principal...");
            Console.ReadLine();
        }
    }
}









