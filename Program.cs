using System;

namespace RegistroLibrosBiblioteca
{
    class Program
    {
        static void Main(string[] args)
        {
            Biblioteca biblioteca = new Biblioteca();

            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine(
                    "========================================"
                );

                Console.WriteLine(
                    "       REGISTRO DE LIBROS"
                );

                Console.WriteLine(
                    "            BIBLIOTECA"
                );

                Console.WriteLine(
                    "========================================"
                );

                Console.WriteLine(
                    "1. Registrar libro"
                );

                Console.WriteLine(
                    "2. Mostrar libros"
                );

                Console.WriteLine(
                    "3. Buscar libro"
                );

                Console.WriteLine(
                    "4. Eliminar libro"
                );

                Console.WriteLine(
                    "5. Prestar libro"
                );

                Console.WriteLine(
                    "6. Devolver libro"
                );

                Console.WriteLine(
                    "7. Buscar libros por autor"
                );

                Console.WriteLine(
                    "8. Mostrar categorías"
                );

                Console.WriteLine(
                    "9. Mostrar autores"
                );

                Console.WriteLine(
                    "10. Mostrar reporte"
                );

                Console.WriteLine(
                    "11. Salir"
                );

                Console.WriteLine(
                    "========================================"
                );

                Console.Write(
                    "Seleccione una opción: "
                );

                if (!int.TryParse(
                        Console.ReadLine(),
                        out opcion))
                {
                    opcion = 0;
                }

                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        biblioteca.AgregarLibro();
                        break;

                    case 2:
                        biblioteca.MostrarLibros();
                        break;

                    case 3:
                        biblioteca.BuscarLibro();
                        break;

                    case 4:
                        biblioteca.EliminarLibro();
                        break;

                    case 5:
                        biblioteca.PrestarLibro();
                        break;

                    case 6:
                        biblioteca.DevolverLibro();
                        break;

                    case 7:
                        biblioteca.BuscarPorAutor();
                        break;

                    case 8:
                        biblioteca.MostrarCategorias();
                        break;

                    case 9:
                        biblioteca.MostrarAutores();
                        break;

                    case 10:
                        biblioteca.MostrarReporte();
                        break;

                    case 11:
                        Console.WriteLine(
                            "Programa finalizado."
                        );
                        break;

                    default:
                        Console.WriteLine(
                            "Opción inválida."
                        );
                        break;
                }

                if (opcion != 11)
                {
                    Console.WriteLine(
                        "\nPresione ENTER para continuar..."
                    );

                    Console.ReadLine();
                }

            } while (opcion != 11);
        }
    }
}
