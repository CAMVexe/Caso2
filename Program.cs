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
            return $"Código: {Codigo}, Nombre: {Nombre}, Precio: ₡ {Precio}, Stock: {Stock}";
        }
    }


    // menú que va a utilizar las demás clases como main, va de último
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
