using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace RegistroLibrosBiblioteca
{
    public class Biblioteca
    {
        // ==========================================
        // ESTRUCTURAS DE DATOS
        // ==========================================

        // Dictionary principal:
        // Código del libro -> Objeto Libro
        private Dictionary<int, Libro> libros;

        // HashSet para almacenar categorías sin repetir
        private HashSet<string> categorias;

        // Dictionary:
        // Autor -> conjunto de códigos de libros
        private Dictionary<string, HashSet<int>> librosPorAutor;

        // Dictionary:
        // Categoría -> cantidad de libros
        private Dictionary<string, int> cantidadPorCategoria;

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public Biblioteca()
        {
            libros = new Dictionary<int, Libro>();
            categorias = new HashSet<string>();
            librosPorAutor = new Dictionary<string, HashSet<int>>();
            cantidadPorCategoria = new Dictionary<string, int>();
        }

        // ==========================================
        // REGISTRAR LIBRO
        // ==========================================

        public void AgregarLibro()
        {
            Console.WriteLine("===== REGISTRAR LIBRO =====");

            Console.Write("Ingrese el código: ");

            if (!int.TryParse(Console.ReadLine(), out int codigo))
            {
                Console.WriteLine("Código inválido.");
                return;
            }

            if (libros.ContainsKey(codigo))
            {
                Console.WriteLine(
                    "Ya existe un libro con ese código."
                );
                return;
            }

            Console.Write("Ingrese el título: ");
            string titulo = Console.ReadLine();

            Console.Write("Ingrese el autor: ");
            string autor = Console.ReadLine();

            Console.Write("Ingrese la categoría: ");
            string categoria = Console.ReadLine();

            Console.Write("Ingrese el año de publicación: ");

            if (!int.TryParse(
                    Console.ReadLine(),
                    out int anioPublicacion))
            {
                Console.WriteLine(
                    "Año de publicación inválido."
                );
                return;
            }

            Libro nuevoLibro = new Libro(
                codigo,
                titulo,
                autor,
                categoria,
                anioPublicacion
            );

            // Guardar en Dictionary principal
            libros.Add(codigo, nuevoLibro);

            // Agregar categoría al HashSet
            categorias.Add(categoria);

            // Agregar autor y libro
            if (!librosPorAutor.ContainsKey(autor))
            {
                librosPorAutor[autor] =
                    new HashSet<int>();
            }

            librosPorAutor[autor].Add(codigo);

            // Actualizar cantidad por categoría
            if (!cantidadPorCategoria.ContainsKey(categoria))
            {
                cantidadPorCategoria[categoria] = 0;
            }

            cantidadPorCategoria[categoria]++;

            Console.WriteLine(
                "\nLibro registrado correctamente."
            );
        }

        // ==========================================
        // MOSTRAR LIBROS
        // ==========================================

        public void MostrarLibros()
        {
            Console.WriteLine("===== LIBROS REGISTRADOS =====");

            if (libros.Count == 0)
            {
                Console.WriteLine(
                    "No existen libros registrados."
                );
                return;
            }

            foreach (Libro libro in libros.Values)
            {
                libro.MostrarLibro();
            }
        }

        // ==========================================
        // BUSCAR LIBRO
        // ==========================================

        public void BuscarLibro()
        {
            Console.WriteLine("===== BUSCAR LIBRO =====");

            Console.Write("Ingrese el código del libro: ");

            if (!int.TryParse(
                    Console.ReadLine(),
                    out int codigo))
            {
                Console.WriteLine(
                    "Código inválido."
                );
                return;
            }

            // INICIO DEL TIEMPO DE EJECUCIÓN
            Stopwatch cronometro =
                Stopwatch.StartNew();

            bool encontrado =
                libros.TryGetValue(
                    codigo,
                    out Libro libro
                );

            // FIN DEL TIEMPO DE EJECUCIÓN
            cronometro.Stop();

            if (encontrado)
            {
                Console.WriteLine(
                    "\nLibro encontrado:"
                );

                libro.MostrarLibro();
            }
            else
            {
                Console.WriteLine(
                    "\nLibro no encontrado."
                );
            }

            Console.WriteLine(
                $"\nTiempo de ejecución: " +
                $"{cronometro.ElapsedTicks} ticks"
            );
        }

        // ==========================================
        // ELIMINAR LIBRO
        // ==========================================

        public void EliminarLibro()
        {
            Console.WriteLine("===== ELIMINAR LIBRO =====");

            Console.Write("Ingrese el código del libro: ");

            if (!int.TryParse(
                    Console.ReadLine(),
                    out int codigo))
            {
                Console.WriteLine(
                    "Código inválido."
                );
                return;
            }

            if (!libros.TryGetValue(
                    codigo,
                    out Libro libro))
            {
                Console.WriteLine(
                    "Libro no encontrado."
                );
                return;
            }

            // Eliminar del Dictionary principal
            libros.Remove(codigo);

            // Eliminar del autor
            if (librosPorAutor.ContainsKey(libro.Autor))
            {
                librosPorAutor[libro.Autor].Remove(codigo);

                if (librosPorAutor[libro.Autor].Count == 0)
                {
                    librosPorAutor.Remove(libro.Autor);
                }
            }

            // Actualizar categoría
            if (cantidadPorCategoria.ContainsKey(
                    libro.Categoria))
            {
                cantidadPorCategoria[
                    libro.Categoria
                ]--;

                if (cantidadPorCategoria[
                        libro.Categoria] == 0)
                {
                    cantidadPorCategoria.Remove(
                        libro.Categoria
                    );

                    categorias.Remove(
                        libro.Categoria
                    );
                }
            }

            Console.WriteLine(
                "\nLibro eliminado correctamente."
            );
        }

        // ==========================================
        // PRESTAR LIBRO
        // ==========================================

        public void PrestarLibro()
        {
            Console.WriteLine("===== PRESTAR LIBRO =====");

            Console.Write("Ingrese el código del libro: ");

            if (!int.TryParse(
                    Console.ReadLine(),
                    out int codigo))
            {
                Console.WriteLine(
                    "Código inválido."
                );
                return;
            }

            if (!libros.TryGetValue(
                    codigo,
                    out Libro libro))
            {
                Console.WriteLine(
                    "Libro no encontrado."
                );
                return;
            }

            if (libro.PrestarLibro())
            {
                Console.WriteLine(
                    "\nLibro prestado correctamente."
                );
            }
            else
            {
                Console.WriteLine(
                    "\nEl libro ya se encuentra prestado."
                );
            }
        }

        // ==========================================
        // DEVOLVER LIBRO
        // ==========================================

        public void DevolverLibro()
        {
            Console.WriteLine("===== DEVOLVER LIBRO =====");

            Console.Write("Ingrese el código del libro: ");

            if (!int.TryParse(
                    Console.ReadLine(),
                    out int codigo))
            {
                Console.WriteLine(
                    "Código inválido."
                );
                return;
            }

            if (!libros.TryGetValue(
                    codigo,
                    out Libro libro))
            {
                Console.WriteLine(
                    "Libro no encontrado."
                );
                return;
            }

            if (libro.DevolverLibro())
            {
                Console.WriteLine(
                    "\nLibro devuelto correctamente."
                );
            }
            else
            {
                Console.WriteLine(
                    "\nEl libro ya se encuentra disponible."
                );
            }
        }

        // ==========================================
        // BUSCAR POR AUTOR
        // ==========================================

        public void BuscarPorAutor()
        {
            Console.WriteLine(
                "===== BUSCAR LIBROS POR AUTOR ====="
            );

            Console.Write("Ingrese el autor: ");
            string autor = Console.ReadLine();

            if (!librosPorAutor.ContainsKey(autor))
            {
                Console.WriteLine(
                    "\nNo se encontraron libros de este autor."
                );
                return;
            }

            Console.WriteLine(
                $"\nLibros del autor: {autor}"
            );

            foreach (
                int codigo
                in librosPorAutor[autor])
            {
                if (libros.ContainsKey(codigo))
                {
                    libros[codigo].MostrarLibro();
                }
            }
        }

        // ==========================================
        // MOSTRAR CATEGORÍAS
        // ==========================================

        public void MostrarCategorias()
        {
            Console.WriteLine(
                "===== CATEGORÍAS REGISTRADAS ====="
            );

            if (categorias.Count == 0)
            {
                Console.WriteLine(
                    "No existen categorías registradas."
                );
                return;
            }

            foreach (string categoria in categorias)
            {
                Console.WriteLine(
                    $"- {categoria}"
                );
            }
        }

        // ==========================================
        // MOSTRAR AUTORES
        // ==========================================

        public void MostrarAutores()
        {
            Console.WriteLine(
                "===== AUTORES REGISTRADOS ====="
            );

            if (librosPorAutor.Count == 0)
            {
                Console.WriteLine(
                    "No existen autores registrados."
                );
                return;
            }

            foreach (
                KeyValuePair<
                    string,
                    HashSet<int>> autor
                in librosPorAutor)
            {
                Console.WriteLine(
                    $"{autor.Key}: " +
                    $"{autor.Value.Count} libro(s)"
                );
            }
        }

        // ==========================================
        // REPORTE
        // ==========================================

        public void MostrarReporte()
        {
            ReporteBiblioteca reporte =
                new ReporteBiblioteca(
                    libros,
                    categorias,
                    librosPorAutor,
                    cantidadPorCategoria
                );

            reporte.MostrarReporteGeneral();
        }
    }
}