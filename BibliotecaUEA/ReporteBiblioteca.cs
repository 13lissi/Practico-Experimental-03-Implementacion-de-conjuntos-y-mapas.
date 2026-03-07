using System;
using System.Collections.Generic;
using System.Linq;

namespace BibliotecaUEA
{
    // Se encarga de mostrar reportes del catálogo
    public class ReporteBiblioteca
    {
        private Dictionary<string, string> categorias =
            new Dictionary<string, string>()
            {
                {"000","Computación"},
                {"100","Filosofía"},
                {"200","Religión"},
                {"300","Ciencias Sociales"},
                {"400","Lenguas"},
                {"500","Ciencias"},
                {"600","Tecnología"},
                {"700","Artes"},
                {"800","Literatura"},
                {"900","Historia"}
            };

        public void MostrarCatalogo(Dictionary<string, HashSet<Libro>> catalogo)
        {
            Console.WriteLine("\nCATÁLOGO GENERAL DE LA BIBLIOTECA\n");

            var ordenado = catalogo.OrderBy(c => c.Key);

            foreach (var categoria in ordenado)
            {
                string codigo = categoria.Key;
                string nombre = categorias.ContainsKey(codigo) ? categorias[codigo] : "General";

                Console.WriteLine($"\n[{codigo} - {nombre}] ({categoria.Value.Count} libros)");
                Console.WriteLine(new string('-', 120));

                var libros = categoria.Value.OrderBy(l => l.Titulo);

                foreach (var libro in libros)
                {
                    Console.WriteLine($"{libro.CodigoDewey,-6} | {libro.Titulo,-55} | {libro.Autor,-22} | {libro.Subcategoria,-15} | ISBN:{libro.ISBN}");
                }

                Console.WriteLine("\n>> Presione ENTER para ver la siguiente categoría...");
                Console.ReadLine(); 
            }
            
            Console.WriteLine("\nFin del catálogo.");
        }

        public void MostrarEstadisticas(Dictionary<string, HashSet<Libro>> catalogo)
        {
            Console.WriteLine("\nESTADÍSTICAS DEL CATÁLOGO\n");

            var ordenado = catalogo.OrderBy(c => c.Key);

            foreach (var categoria in ordenado)
            {
                string codigo = categoria.Key;
                string nombre = categorias.ContainsKey(codigo) ? categorias[codigo] : "General";

                Console.WriteLine($"{codigo} - {nombre,-20} : {categoria.Value.Count} libros");
            }
        }
    }
}