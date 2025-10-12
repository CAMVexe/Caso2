using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

namespace Laboratorio1
{

    public class Producto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public float Precio { get; set; }
        public int Stock { get; set; }
        public Producto(string codigo, string nombre, float precio, int stock)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                throw new ArgumentException("El código no puede estar vacío", nameof(codigo));
            }
            
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre no puede estar vacío", nameof(nombre));
            }
            
            if (precio < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(precio), "El precio no puede ser negativo");
            }
            
            if (stock < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(stock), "El stock no puede ser negativo");
            }

            Codigo = codigo;
            Nombre = nombre;
            Precio = precio;
            Stock = stock;
        }
        public override string ToString()
        {
            return $"Código: {Codigo} | Nombre: {Nombre} | Precio (colones): {Precio} | Stock: {Stock}";
        }
    }

    public class Inventario
    {
        private List<Producto> productos;
        public Inventario()
        {
            productos = new List<Producto>();
        }
        public void AgregarProducto(Producto producto)
        {
            if (producto == null)
            {
                throw new ArgumentNullException(nameof(producto), "El producto no puede ser nulo");
            }
            if (productos.Exists(p => p.Codigo == producto.Codigo)) // Verifica elemento por elemento si ya existe un atributo con el mismo código
            {
                throw new InvalidOperationException($"El producto con código {producto.Codigo} ya existe en el inventario");
            }
            productos.Add(producto);
        }
        public void EliminarProducto(string codigo)
        {
            var producto = productos.Find(p => p.Codigo == codigo);
            if (producto == null)
            {
                throw new KeyNotFoundException($"No se encontró un producto con código {codigo}");
            }
            productos.Remove(producto);
        }
        public void ActualizarStock(string codigo, int cantidad, string operacion)
        {
            var producto = productos.Find(p => p.Codigo == codigo);
            if (producto == null)
            {
                throw new KeyNotFoundException($"No se encontró un producto con código {codigo}");
            }

            if (operacion != "sumar" && operacion != "restar")
            {
                throw new ArgumentException("La operación debe ser 'sumar' o 'restar'.", nameof(operacion));
            }

            int nuevoStock = operacion == "sumar" ? producto.Stock + cantidad : producto.Stock - cantidad; // La operación es igual a sumar actúa como "enunciado", ? (if true) ... : (else) ...

            if (nuevoStock < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidad),
                    "La operación no puede dejar el stock en negativo");
            }

            producto.Stock = nuevoStock;
        }

        public List<Producto> BuscarProducto(string nombre)
        {

            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));
            }


            nombre = nombre.ToLower();

            var coincidencias = productos.Where(p => p.Nombre.ToLower().Contains(nombre)).ToList(); // where toma el elemento de la lista completo, p funciona como un "foreach", contains funciona como filtro parcial

            if (coincidencias.Count == 0)
            {
                throw new KeyNotFoundException($"No se encontró ningún producto con nombre que contenga '{nombre}'.");
            }

            return coincidencias;
        }


        public List<Producto> ListarProductos()
        {
            return productos;
        }
    }




    // menú que va a utilizar las demás clases como main, va de último
    public class Menu
    {
        static void Main()
        {
            Inventario inventario = new Inventario();
            string opcion;

            do
            {
                Console.WriteLine("BIENVENID@ AL SISTEMA DE INVENTARIO ELECTROMARKET");
                Console.WriteLine("**************************************************\n");
                Console.WriteLine("Seleccione una opción: \n");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Eliminar producto");
                Console.WriteLine("3. Actualizar stock");
                Console.WriteLine("4. Buscar producto");
                Console.WriteLine("5. Listar productos");
                Console.WriteLine("6. Salir");
                Console.Write("\n Opción: ");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        try
                        {
                            Console.Write("Ingrese el código del producto: ");
                            string codigo = Console.ReadLine();

                            Console.Write("Ingrese el nombre del producto: ");
                            string nombre = Console.ReadLine();

                            Console.Write("Ingrese el precio del producto: ");
                            float precio = float.Parse(Console.ReadLine());

                            Console.Write("Ingrese el stock del producto: ");
                            int stock = int.Parse(Console.ReadLine());

                            Producto nuevoProducto = new Producto(codigo, nombre, precio, stock); // Crea un objeto necesario como parámetro de AgregarProducto
                            inventario.AgregarProducto(nuevoProducto);

                            Console.WriteLine("\nProducto agregado exitosamente.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\nError: {ex.Message}");
                        }
                        break;

                    case "2":
                        try
                        {
                            Console.Write("Ingrese el código del producto a eliminar: ");
                            string codigoEliminar = Console.ReadLine();

                            inventario.EliminarProducto(codigoEliminar);

                            Console.WriteLine("\nProducto eliminado exitosamente.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\nError: {ex.Message}");
                        }
                        break;

                    case "3":
                        try
                        {
                            Console.Write("Ingrese el código del producto para actualizar stock: ");
                            string codigoActualizar = Console.ReadLine();

                            Console.Write("¿Desea sumar o restar stock? (sumar/restar): ");
                            string operacion = Console.ReadLine().ToLower();

                            Console.Write("Ingrese la cantidad: ");
                            int cantidad = int.Parse(Console.ReadLine());

                            inventario.ActualizarStock(codigoActualizar, cantidad, operacion);

                            Console.WriteLine("\nStock actualizado exitosamente.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\nError: {ex.Message}");
                        }
                        break;

                    case "4":
                        try
                        {
                            Console.Write("Ingrese el nombre del producto a buscar: ");
                            string nombreBuscar = Console.ReadLine();

                            var resultados = inventario.BuscarProducto(nombreBuscar);
                            Console.WriteLine("\nProductos encontrados:");

                            foreach (var producto in resultados)
                            {
                                Console.WriteLine(producto);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\nError: {ex.Message}");
                        }
                        break;

                    case "5":
                        var productos = inventario.ListarProductos();
                        if (productos.Count == 0)
                            Console.WriteLine("\nNo hay productos en el inventario.");
                        else
                        {
                            Console.WriteLine("\nLista de productos:");
                            foreach (var producto in productos)
                                Console.WriteLine($"\n{producto}");
                        }
                        break;

                    case "6":
                        Console.WriteLine("\n Hasta luego, saliendo...");
                        break;

                    default:
                        Console.WriteLine("\nOpción inválida. Intente de nuevo.");
                        break;
                }

            } while (opcion != "6");
        }
    }
}
