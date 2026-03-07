using System;
using System.Collections.Generic;

namespace BibliotecaUEA
{
    class Program
    {
        static void Main(string[] args)
        {
            // Instanciamos los gestores principales del sistema
            BibliotecaManager manager = new BibliotecaManager();
            ReporteBiblioteca reporte = new ReporteBiblioteca();

            // Mostramos el encabezado inicial
            MostrarBienvenida();

            // Generamos 1000 libros automáticamente para simular una base de datos
            for (int i = 1; i <= 1000; i++)
            {
                Libro libro = GeneradorDatos.GenerarLibro(i);
                manager.RegistrarLibro(libro);
            }

            Console.WriteLine("Sistema listo.\n");

            bool continuar = true;

            // Bucle principal del sistema
            while (continuar)
            {
                MostrarMenu();

                string opcion = Console.ReadLine() ?? "";

                switch (opcion)
                {
                    case "1":
                        RegistrarLibro(manager);
                        break;

                    case "2":
                        BuscarPorISBN(manager);
                        break;

                    case "3":
                        BuscarPorTitulo(manager);
                        break;

                    case "4":
                        reporte.MostrarCatalogo(manager.ObtenerCatalogo());
                        break;

                    case "5":
                        reporte.MostrarEstadisticas(manager.ObtenerCatalogo());
                        break;

                    case "6":
                        continuar = false;
                        Console.WriteLine("\nCerrando sistema... ¡Hasta pronto!");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente.");
                        break;
                }
            }
        }

        // Metodo para mostrar el banner inicial
        static void MostrarBienvenida()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("         BIBLIOTECA DIGITAL UEA");
            Console.WriteLine("Universidad Estatal Amazónica");
            Console.WriteLine("Sistema de Gestión Bibliográfica");
            Console.WriteLine("=========================================\n");

            Console.WriteLine("Inicializando base de datos de prueba...\n");
            Console.WriteLine("Se generarán automáticamente 1000 libros");
            Console.WriteLine("para simular un catálogo bibliográfico real.\n");
            Console.WriteLine("Los libros se clasifican mediante");
            Console.WriteLine("el Sistema Decimal Dewey (DDC).\n");
        }

        // Metodo para mostrar el menu principal
        static void MostrarMenu()
        {
            Console.WriteLine("1. Registrar nuevo libro");
            Console.WriteLine("2. Buscar libro por ISBN");
            Console.WriteLine("3. Buscar libro por título");
            Console.WriteLine("4. Mostrar catálogo completo");
            Console.WriteLine("5. Mostrar estadísticas");
            Console.WriteLine("6. Salir");
            Console.Write("\nSeleccione una opción: ");
        }
        static void RegistrarLibro(BibliotecaManager manager)
        {
            Console.WriteLine("\nREGISTRO DE NUEVO LIBRO\n");

            Console.Write("ISBN: ");
            string isbn = Console.ReadLine() ?? "";

            Console.Write("Título: ");
            string titulo = Console.ReadLine() ?? "";

            Console.Write("Autor: ");
            string autor = Console.ReadLine() ?? "";

            Console.Write("Código Dewey (ej: 500.1): ");
            string codigo = Console.ReadLine() ?? "";

            Console.Write("Subcategoría: ");
            string subcategoria = Console.ReadLine() ?? "";

            // Validación para evitar datos vacíos
            if (string.IsNullOrWhiteSpace(isbn) ||
                string.IsNullOrWhiteSpace(titulo) ||
                string.IsNullOrWhiteSpace(autor) ||
                string.IsNullOrWhiteSpace(codigo))
            {
                Console.WriteLine("\nDatos incompletos. El libro no pudo registrarse.\n");
                return;
            }

            Libro libro = new Libro
            {
                ISBN = isbn,
                Titulo = titulo,
                Autor = autor,
                CodigoDewey = codigo,
                Subcategoria = subcategoria
            };

            // Se registra el libro en el catálogo
            // Internamente se usa:
            // Dictionary (mapa) para organizar categorías
            // HashSet (conjunto) para evitar duplicados
            bool agregado = manager.RegistrarLibro(libro);

            if (agregado)
            {
                Console.WriteLine("\nLibro registrado correctamente.\n");
            }
            else
            {
                Console.WriteLine("\nEl libro ya existe en el sistema (ISBN duplicado).\n");
            }
        }

        // Busca un libro por su ISBN exacto
        static void BuscarPorISBN(BibliotecaManager manager)
        {
            Console.Write("\nIngrese el ISBN: ");
            string isbn = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(isbn))
            {
                Console.WriteLine("El ISBN no puede estar vacío.");
                return;
            }

            Libro? libro = manager.BuscarPorISBN(isbn);

            if (libro != null)
            {
                Console.WriteLine($"\nENCONTRADO: {libro.CodigoDewey} | {libro.Titulo} | {libro.Autor} | ISBN:{libro.ISBN}\n");
            }
            else
            {
                Console.WriteLine("\nLibro no encontrado en la base de datos.\n");
            }
        }

        // Busca libros que contengan parte del título
        static void BuscarPorTitulo(BibliotecaManager manager)
        {
            Console.Write("\nIngrese parte del título: ");
            string titulo = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(titulo))
            {
                Console.WriteLine("El título no puede estar vacío.");
                return;
            }

            List<Libro> resultados = manager.BuscarPorTitulo(titulo);

            if (resultados.Count == 0)
            {
                Console.WriteLine("\nNo se encontraron libros con ese título.\n");
                return;
            }

            Console.WriteLine($"\n--- Se encontraron {resultados.Count} resultados ---");

            foreach (var libro in resultados)
            {
                Console.WriteLine($"{libro.CodigoDewey} | {libro.Titulo} | {libro.Autor} | ISBN:{libro.ISBN}");
            }

            Console.WriteLine();
        }
    }
}