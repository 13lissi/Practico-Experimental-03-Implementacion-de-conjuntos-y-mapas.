using System;
using System.Collections.Generic;
using System.Linq;

namespace BibliotecaUEA
{
    // Administra el catálogo de libros de la biblioteca
    public class BibliotecaManager
    {
        // MAPA PRINCIPAL DEL CATÁLOGO
        // La clave representa la categoría principal Dewey (000,100,200...)
        // El valor es un conjunto de libros pertenecientes a esa categoría
        // Se utiliza HashSet para evitar duplicados dentro de la categoría
        private readonly Dictionary<string, HashSet<Libro>> catalogo = [];

        // ÍNDICE SECUNDARIO POR ISBN
        // Este mapa permite acceder directamente a un libro usando su ISBN
        // Gracias a esto la búsqueda pasa de O(n) a O(1)
        private readonly Dictionary<string, Libro> indiceISBN = [];

        // Registra un libro dentro del sistema
        public bool RegistrarLibro(Libro libro)
        {
            // Primero verificamos si el ISBN ya existe en el índice
            // Esto evita registrar libros duplicados
            if (indiceISBN.ContainsKey(libro.ISBN))
            {
                return false;
            }

            // Obtenemos la categoría principal Dewey
            string categoriaPrincipal = string.Concat(libro.CodigoDewey.AsSpan(0, 1), "00");

            // Si la categoría aún no existe en el mapa, la creamos
            if (!catalogo.TryGetValue(categoriaPrincipal, out HashSet<Libro>? conjuntoLibros))
            {
                conjuntoLibros = [];
                catalogo[categoriaPrincipal] = conjuntoLibros;
            }

            // Insertamos el libro en el conjunto correspondiente
            conjuntoLibros.Add(libro);

            // Registramos también el libro en el índice ISBN
            // Esto permite búsquedas directas
            indiceISBN[libro.ISBN] = libro;

            return true;
        }

        // Devuelve el catálogo completo
        public Dictionary<string, HashSet<Libro>> ObtenerCatalogo()
        {
            return catalogo;
        }

        // Búsqueda optimizada por ISBN
        public Libro? BuscarPorISBN(string isbn)
        {
            indiceISBN.TryGetValue(isbn, out Libro? libro);
            return libro;
        }

        // Búsqueda por coincidencia de título
        // En este caso se recorre el catálogo completo
        public List<Libro> BuscarPorTitulo(string titulo)
        {
            return catalogo.Values
                .SelectMany(libros => libros)
                .Where(libro => libro.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase))
                .OrderBy(libro => libro.Titulo)
                .ToList();
        }
    }
}