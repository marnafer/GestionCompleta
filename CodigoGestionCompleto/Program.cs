using System;
using System.IO; // manejan los archivos
using System.Collections.Generic;
public class GestionPedidos
{
    public struct Producto
    {
        public string Nombre;
        public string Descripcion;
        public string Proveedor;
        public double Precio;

        public override string ToString()
        {
            return $"{Nombre}|{Descripcion}|{Proveedor}|{Precio}";
        }

        public static Producto FromString(string data)
        {
            var parts = data.Split('|');
            return new Producto
            {
                Nombre = parts[0],
                Descripcion = parts[1],
                Proveedor = parts[2],
                Precio = double.Parse(parts[3])
            };
        }
    }

    public struct Pedido
    {
        public int IdPedido;
        public Producto Producto;
        public int Cantidad;

        public override string ToString()
        {
            return $"{IdPedido}|{Producto.ToString()}|{Cantidad}";
        }

        public static Pedido FromString(string data)
        {
            var parts = data.Split('|');
            return new Pedido
            {
                IdPedido = int.Parse(parts[0]),
                Producto = new Producto
                {
                    Nombre = parts[1],
                    Descripcion = parts[2],
                    Proveedor = parts[3],
                    Precio = double.Parse(parts[4])
                },
                Cantidad = int.Parse(parts[5])
            };
        }
    }

    static List<Producto> productos = new List<Producto>();
    static List<Pedido> pedidos = new List<Pedido>();

    const string archivoProductos = "productos.txt";
    const string archivoPedidos = "pedidos.txt";

    static void Main()
    {
        CargarDatos(); // leer tanto los productos como los pedidos de los archivos

        string[] opciones = {
            "Agregar Producto",
            "Mostrar Productos",
            "Eliminar Producto",
            "Editar Producto",
            "Agregar Pedido",
            "Mostrar Pedidos",
            "Eliminar Pedido",
            "Generar Reporte de Ventas",
            "Salir"
        };

        int seleccion = 0;
        ConsoleKey tecla;

        do
        {
            tituloSistema();
            for (int i = 0; i < opciones.Length; i++)
            {
                if (i == seleccion)
                {
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                Console.WriteLine($"║  {opciones[i].PadRight(Console.WindowWidth - 4)}║");
                Console.ResetColor();
            }
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.WriteLine("Use flechas para navegar y Enter para seleccionar.");

            tecla = Console.ReadKey(true).Key;

            if (tecla == ConsoleKey.UpArrow && seleccion > 0) seleccion--;
            else if (tecla == ConsoleKey.DownArrow && seleccion < opciones.Length - 1) seleccion++;
            else if (tecla == ConsoleKey.Enter)
            {
                Console.Clear();
                switch (seleccion)
                {
                    case 0: AgregarProducto(); break;
                    case 1: MostrarProductos(); break;
                    case 2: EliminarProducto(); break;
                    case 3: EditarProducto(); break;
                    case 4: AgregarPedido(); break;
                    case 5: MostrarPedidos(); break;
                    case 6: EliminarPedido(); break;
                    case 7: GenerarReporteVentas(); break;
                    case 8:
                        GuardarDatos();
                        Console.WriteLine("Saliendo y guardando los datos...");
                        return;
                }
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (true);
    }

    static void tituloSistema()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════╗");
        Console.WriteLine("║     *  SISTEMA DE GESTIÓN DE PEDIDOS  *  ║");
        Console.WriteLine("╠══════════════════════════════════════════╣");

    }
    static void AgregarProducto()
    {
        tituloSistema();
        Producto p = new Producto();
        Console.Write("Ingrese nombre del producto: ");
        p.Nombre = Console.ReadLine();

        Console.Write("Ingrese descripción: ");
        p.Descripcion = Console.ReadLine();

        Console.Write("Ingrese proveedor: ");
        p.Proveedor = Console.ReadLine();

        Console.Write("Ingrese precio: ");
        while (!double.TryParse(Console.ReadLine(), out p.Precio))
        {
            Console.Write("Precio inválido. Intente nuevamente: ");
        }

        productos.Add(p);
        Console.WriteLine("\n>>> Producto agregado correctamente.");
    }

    static void MostrarProductos_old()
    {
        tituloSistema();
        if (productos.Count == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        Console.WriteLine("\n=== Lista de Productos ===\n");
        for (int i = 0; i < productos.Count; i++)
        {
            var p = productos[i];
            Console.WriteLine($"ID: {i + 1} | {p.Nombre} - {p.Descripcion} | {p.Proveedor} | ${p.Precio:F2}");
        }
    }

    static void MostrarProductos()
    {
        tituloSistema();
        if (productos.Count == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        Console.WriteLine("\n=== Lista de Productos ===\n");

        // Encabezado
        Console.WriteLine($"{"ID",3} {"Nombre",-20} {"Descripción",-25} {"Proveedor",-20} {"Precio",10}");
        Console.WriteLine(new string('─', 80));

        // Lista de productos
        for (int i = 0; i < productos.Count; i++)
        {
            var p = productos[i];
            Console.WriteLine($"{i + 1,3} {p.Nombre,-20} {p.Descripcion,-25} {p.Proveedor,-20} ${p.Precio,8:F2}");
        }

        Console.Write("\n¿Desea buscar productos por texto? (S/N): ");
        string respuesta = Console.ReadLine().Trim().ToUpper();
        if (respuesta == "S")
        {
            Console.Write("Ingrese parte del texto para buscar (en nombre, descripción o proveedor): ");
            string filtro = Console.ReadLine().Trim().ToLower();

            var resultado = productos.FindAll(p =>
                p.Nombre.ToLower().Contains(filtro) ||
                p.Descripcion.ToLower().Contains(filtro) ||
                p.Proveedor.ToLower().Contains(filtro)
            );

            Console.WriteLine("\n=== Resultado de la Búsqueda ===\n");

            if (resultado.Count == 0)
            {
                Console.WriteLine("No se encontraron productos que coincidan con el filtro.");
            }
            else
            {
                // Encabezado para los resultados filtrados
                Console.WriteLine($"{"ID",3} {"Nombre",-20} {"Descripción",-25} {"Proveedor",-20} {"Precio",10}");
                Console.WriteLine(new string('-', 80));

                for (int i = 0; i < resultado.Count; i++)
                {
                    var p = resultado[i];
                    Console.WriteLine($"{i + 1,3} {p.Nombre,-20} {p.Descripcion,-25} {p.Proveedor,-20} ${p.Precio,8:F2}");
                }
            }
        }
    }


    static void EditarProducto()
    {
        tituloSistema();
        MostrarProductos();
        if (productos.Count == 0) return;

        Console.Write("\nIngrese el ID del producto a editar (o 'S' para salir): ");
        string entrada = Console.ReadLine();
        if (entrada.ToUpper() == "S") return;

        int id;
        while (!int.TryParse(entrada, out id) || id < 1 || id > productos.Count)
        {
            Console.Write("ID inválido. Ingrese un ID válido o 'S' para salir: ");
            entrada = Console.ReadLine();
            if (entrada.ToUpper() == "S") return;
        }

        Producto producto = productos[id - 1];  // 0 4

        Console.WriteLine("\n=== Edición del Producto ===");
        Console.WriteLine($"Nombre actual: {producto.Nombre}");
        Console.Write("Nuevo nombre (o Enter para mantener): ");
        string nuevoNombre = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(nuevoNombre)) // si es distinto a Enter Null
            producto.Nombre = nuevoNombre;

        Console.WriteLine($"Descripción actual: {producto.Descripcion}");
        Console.Write("Nueva descripción (o Enter para mantener): ");
        string nuevaDescripcion = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(nuevaDescripcion))
            producto.Descripcion = nuevaDescripcion;

        Console.WriteLine($"Proveedor actual: {producto.Proveedor}");
        Console.Write("Nuevo proveedor (o Enter para mantener): ");
        string nuevoProveedor = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(nuevoProveedor))
            producto.Proveedor = nuevoProveedor;

        Console.WriteLine($"Precio actual: {producto.Precio}");
        Console.Write("Nuevo precio (o Enter para mantener): ");
        string precioStr = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(precioStr))
        {
            if (double.TryParse(precioStr, out double nuevoPrecio))
                producto.Precio = nuevoPrecio;
            else
                Console.WriteLine("⚠ Precio inválido, se mantiene el valor anterior.");
        }

        productos[id - 1] = producto;  // actualizo el array de productos con el nuevo dato
        Console.WriteLine("\n✅ Producto actualizado correctamente.");
    }


    static void AgregarPedido()
    {
        tituloSistema();
        MostrarProductos();
        if (productos.Count == 0) return;

        Console.Write("\nIngrese el ID del producto: ");
        int id;
        while (!int.TryParse(Console.ReadLine(), out id) || id < 1 || id > productos.Count)
        {
            Console.Write("ID inválido. Intente nuevamente: ");
        }

        Console.Write("Ingrese cantidad: ");
        int cantidad;
        while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
        {
            Console.Write("Cantidad inválida. Intente nuevamente: ");
        }

        Pedido nuevo = new Pedido
        {
            IdPedido = pedidos.Count + 1,
            Producto = productos[id - 1],
            Cantidad = cantidad
        };
        pedidos.Add(nuevo);
        Console.WriteLine("\n>>> Pedido registrado correctamente.");
    }

    static void MostrarPedidos()
    {
        tituloSistema();
        if (pedidos.Count == 0)
        {
            Console.WriteLine("No hay pedidos registrados.");
            return;
        }

        Console.WriteLine("\n=== Lista de Pedidos ===\n");

        // Encabezado
        Console.WriteLine($"{"ID",5} {"Producto",-20} {"Cantidad",10} {"Precio Unit.",14} {"Total",10}");
        Console.WriteLine(new string('-', 65));

        // Contenido
        foreach (var p in pedidos)
        {
            double total = p.Cantidad * p.Producto.Precio;
            Console.WriteLine($"{p.IdPedido,5} {p.Producto.Nombre,-20} {p.Cantidad,10} ${p.Producto.Precio,12:F2} ${total,10:F2}");
        }
    }


    static void GenerarReporteVentas()
    {
        tituloSistema();
        if (pedidos.Count == 0)
        {
            Console.WriteLine("No hay ventas para reportar.");
            return;
        }

        double total = 0;
        Console.WriteLine("\n=== Reporte de Ventas ===\n");

        // Encabezado detalle
        Console.WriteLine($"{"ID",5} {"Producto",-20} {"Cantidad",10} {"Precio Unit.",14} {"Subtotal",10}");
        Console.WriteLine(new string('─', 68));

        foreach (var p in pedidos)
        {
            double subtotal = p.Cantidad * p.Producto.Precio;
            total += subtotal;
            Console.WriteLine($"{p.IdPedido,5} {p.Producto.Nombre,-20} {p.Cantidad,10} ${p.Producto.Precio,12:F2} ${subtotal,10:F2}");
        }

        Console.WriteLine(new string('─', 68));  // ASCII Alt+196 ─
        Console.WriteLine($"{"",42}{"Total:",10} ${total,10:F2}");

        // RESUMEN DE VENTAS POR PRODUCTO
        Console.WriteLine("\n=== Resumen de Ventas por Producto ===\n");
        Console.WriteLine($"{"Producto",-25} {"Total Vendido",15} {"Subtotal",12}");
        Console.WriteLine(new string('─', 55));

        var resumen = new Dictionary<string, (int cantidad, double subtotal)>();

        foreach (var p in pedidos)
        {
            string nombre = p.Producto.Nombre;
            double subtotal = p.Cantidad * p.Producto.Precio;

            if (resumen.ContainsKey(nombre))
            {
                var existente = resumen[nombre];
                resumen[nombre] = (existente.cantidad + p.Cantidad, existente.subtotal + subtotal);
            }
            else
            {
                resumen[nombre] = (p.Cantidad, subtotal);
            }
        }

        foreach (var item in resumen)
        {
            Console.WriteLine($"{item.Key,-25} {item.Value.cantidad,15} ${item.Value.subtotal,10:F2}");
        }
    }





    static void CargarDatos()
    {
        if (File.Exists(archivoProductos))
        {
            foreach (var linea in File.ReadAllLines(archivoProductos))
            {
                productos.Add(Producto.FromString(linea));
            }
        }
        if (File.Exists(archivoPedidos))
        {
            foreach (var linea in File.ReadAllLines(archivoPedidos))
            {
                pedidos.Add(Pedido.FromString(linea));
            }
        }
    }

    static void GuardarDatos()
    {
        File.WriteAllLines(archivoProductos, productos.ConvertAll(p => p.ToString()));
        File.WriteAllLines(archivoPedidos, pedidos.ConvertAll(p => p.ToString()));
    }


    static void EliminarProducto()
    {
        MostrarProductos();
        if (productos.Count == 0) return;

        Console.Write("\nIngrese el ID del producto a eliminar (o 'S' para salir): ");
        string entrada = Console.ReadLine();
        if (entrada.ToUpper() == "S") return;

        int id;
        while (!int.TryParse(entrada, out id) || id < 1 || id > productos.Count)
        {
            Console.Write("ID inválido. Ingrese un ID válido o 'S' para salir: ");
            entrada = Console.ReadLine();
            if (entrada.ToUpper() == "S") return;
        }

        productos.RemoveAt(id - 1);
        Console.WriteLine("Producto eliminado correctamente.");
    }

    static void EliminarPedido()
    {
        MostrarPedidos();
        if (pedidos.Count == 0) return;

        Console.Write("\nIngrese el ID del pedido a eliminar (o 'S' para salir): ");
        string entrada = Console.ReadLine();
        if (entrada.ToUpper() == "S") return;

        int id;
        while (!int.TryParse(entrada, out id) || id < 1 || id > pedidos.Count)
        {
            Console.Write("ID inválido. Ingrese un ID válido o 'S' para salir: ");
            entrada = Console.ReadLine();
            if (entrada.ToUpper() == "S") return;
        }

        pedidos.RemoveAt(id - 1);
        Console.WriteLine("Pedido eliminado correctamente.");
    }

}
