using System;

namespace RegistroLibrosBiblioteca
{
    public class Libro
    {
        // Atributos
        public int Codigo { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Categoria { get; set; }
        public int AnioPublicacion { get; set; }
        public bool Disponible { get; set; }

        // Constructor
        public Libro(
            int codigo,
            string titulo,
            string autor,
            string categoria,
            int anioPublicacion)
        {
            Codigo = codigo;
            Titulo = titulo;
            Autor = autor;
            Categoria = categoria;
            AnioPublicacion = anioPublicacion;
            Disponible = true;
        }

        // Método para mostrar información
        public void MostrarLibro()
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Código: {Codigo}");
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Categoría: {Categoria}");
            Console.WriteLine($"Año de publicación: {AnioPublicacion}");
            Console.WriteLine(
                $"Estado: {(Disponible ? "Disponible" : "Prestado")}"
            );
        }

        // Método para prestar
        public bool PrestarLibro()
        {
            if (!Disponible)
            {
                return false;
            }

            Disponible = false;
            return true;
        }

        // Método para devolver
        public bool DevolverLibro()
        {
            if (Disponible)
            {
                return false;
            }

            Disponible = true;
            return true;
        }
    }
}