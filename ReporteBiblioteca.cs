using System;
using System.Collections.Generic;

namespace RegistroLibrosBiblioteca
{
    public class ReporteBiblioteca
    {
        private Dictionary<int, Libro> libros;
        private HashSet<string> categorias;
        private Dictionary<string, HashSet<int>> librosPorAutor;
        private Dictionary<string, int> cantidadPorCategoria;

        // Constructor
        public ReporteBiblioteca(
            Dictionary<int, Libro> libros,
            HashSet<string> categorias,
            Dictionary<string, HashSet<int>> librosPorAutor,
            Dictionary<string, int> cantidadPorCategoria)
        {
            this.libros = libros;
            this.categorias = categorias;
            this.librosPorAutor = librosPorAutor;
            this.cantidadPorCategoria =
                cantidadPorCategoria;
        }

        // ==========================================
        // REPORTE GENERAL
        // ==========================================

        public void MostrarReporteGeneral()
        {
            Console.WriteLine(
                "\n========================================"
            );

            Console.WriteLine(
                "       REPORTE GENERAL BIBLIOTECA"
            );

            Console.WriteLine(
                "========================================"
            );

            int disponibles = 0;
            int prestados = 0;

            foreach (Libro libro in libros.Values)
            {
                if (libro.Disponible)
                {
                    disponibles++;
                }
                else
                {
                    prestados++;
                }
            }

            Console.WriteLine(
                $"Total de libros: {libros.Count}"
            );

            Console.WriteLine(
                $"Total de autores: {librosPorAutor.Count}"
            );

            Console.WriteLine(
                $"Total de categorías: {categorias.Count}"
            );

            Console.WriteLine(
                $"Libros disponibles: {disponibles}"
            );

            Console.WriteLine(
                $"Libros prestados: {prestados}"
            );

            Console.WriteLine(
                "\n===== LIBROS POR CATEGORÍA ====="
            );

            foreach (
                KeyValuePair<string, int> categoria
                in cantidadPorCategoria)
            {
                Console.WriteLine(
                    $"{categoria.Key}: {categoria.Value}"
                );
            }

            Console.WriteLine(
                "\n===== AUTORES REGISTRADOS ====="
            );

            foreach (
                KeyValuePair<string, HashSet<int>> autor
                in librosPorAutor)
            {
                Console.WriteLine(
                    $"{autor.Key}: {autor.Value.Count} libro(s)"
                );
            }

            Console.WriteLine(
                "========================================"
            );
        }
    }
}