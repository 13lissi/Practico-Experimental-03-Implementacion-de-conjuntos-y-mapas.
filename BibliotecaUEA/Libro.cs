using System;

namespace BibliotecaUEA
{
    // Representa un libro dentro del sistema de biblioteca
    public class Libro
    {
        public required string ISBN { get; set; }
        public required string Titulo { get; set; }
        public required string Autor { get; set; }
        public required string CodigoDewey { get; set; }
        public required string Subcategoria { get; set; }

        // Dos libros se consideran iguales si tienen el mismo ISBN
        // Esto permite evitar duplicados cuando se usan estructuras como HashSet
        public override bool Equals(object? obj)
        {
            if (obj is Libro otro)
            {
                return ISBN == otro.ISBN;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return ISBN.GetHashCode();
        }
    }
}