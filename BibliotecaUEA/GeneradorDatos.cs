using System;

namespace BibliotecaUEA
{
    // Genera libros de prueba para simular una base de datos real
    // Esta clase permite poblar automáticamente el sistema con muchos libros
    // para poder probar las estructuras de datos y las funcionalidades de búsqueda y reporte
    public static class GeneradorDatos
    {
        // Generador de números aleatorios utilizado para seleccionar
        // elementos al azar de los arreglos
        private static readonly Random rnd = new();

        static readonly string[] sustantivos =
        {
            "Conceptos","Fundamentos","Introducción","Teoría","Manual",
            "Guía","Principios","Estudios","Bases","Elementos",
            "Perspectivas","Análisis","Exploración","Compendio"
        };

        static readonly string[] temas =
        {
            "de programación",
            "de historia",
            "de matemáticas",
            "de sistemas",
            "de ciencia",
            "de ingeniería",
            "de filosofía",
            "de economía",
            "de tecnología",
            "de educación",
            "de física",
            "de redes",
            "de inteligencia artificial",
            "de bases de datos"
        };

        static readonly string[] enfoques =
        {
            "básicos",
            "avanzados",
            "aplicados",
            "modernos",
            "prácticos",
            "profesionales",
            "experimentales",
            "contemporáneos",
            "teóricos",
            "especializados"
        };

        static readonly string[] nombres =
        {
            "Alan","Ada","Linus","Grace","Dennis","Margaret","Tim","Robert",
            "Donald","Barbara","Ken","James","Niklaus","Brian"
        };

        static readonly string[] apellidos =
        {
            "Turing","Lovelace","Torvalds","Hopper","Ritchie","Hamilton",
            "Martin","Knuth","Liskov","Kernighan","Stroustrup","Wirth"
        };

        // Códigos de clasificación del Sistema Decimal Dewey
        // Representan distintas áreas del conocimiento
        static readonly string[] codigosDewey =
        {
            "000.1","005.1","005.3",
            "100.1","120.1",
            "200.1","220.1",
            "300.1","320.1",
            "400.1","410.1",
            "500.1","510.2",
            "600.1","620.1",
            "700.1","780.1",
            "800.1","820.1",
            "900.1","910.1"
        };

        // Subcategorías temáticas para describir mejor el libro
        static readonly string[] subcategorias =
        {
            "Informática","Programación","Algoritmos",
            "Filosofía","Lógica",
            "Economía","Educación",
            "Matemáticas","Física",
            "Ingeniería","Electrónica",
            "Arte","Música",
            "Novela","Ensayo",
            "Historia","Geografía"
        };

        // Metodo que genera un libro con datos aleatorios
        // El parámetro "indice" se utiliza para garantizar que el ISBN sea único
        public static Libro GenerarLibro(int indice)
        {
            // Generación de un título combinando tres partes
            // Esto aumenta considerablemente la variedad de títulos posibles
            string titulo =
                sustantivos[rnd.Next(sustantivos.Length)] + " " +
                temas[rnd.Next(temas.Length)] + " " +
                enfoques[rnd.Next(enfoques.Length)];

            // Generación del nombre del autor
            string autor =
                nombres[rnd.Next(nombres.Length)] + " " +
                apellidos[rnd.Next(apellidos.Length)];

            // Creación del objeto libro con información generada
            return new Libro
            {
                // ISBN simulado (único gracias al índice)
                ISBN = "978-" + rnd.Next(1000, 9999) + "-" + indice,

                // Información bibliográfica
                Titulo = titulo,
                Autor = autor,

                // Clasificación Dewey
                CodigoDewey = codigosDewey[rnd.Next(codigosDewey.Length)],

                // Subcategoría temática
                Subcategoria = subcategorias[rnd.Next(subcategorias.Length)]
            };
        }
    }
}