// See https://aka.ms/new-console-template for more information
using System;

namespace SistemaResidencialLasTorres
{
    class Program
    {
        static void Main(string[] args)
        {
            ComplejoResidencial sistema = new ComplejoResidencial();

            int opcion;

            do
            {
                Console.Clear();


                Console.Clear();

                Console.Clear();
                Console.WriteLine("===== SISTEMA RESIDENCIAL LAS TORRES =====");
                Console.WriteLine("1. Registrar Ocupante");
                Console.WriteLine("2. Consultar Ubicación");
                Console.WriteLine("3. Búsqueda por Nombre/Apellido");
                Console.WriteLine("4. Listado por Tipo de Ocupación (ej. Airbnb)");
                Console.WriteLine("5. Reporte de Ocupación");
                Console.WriteLine("6. Mudanza (mover residente)");
                Console.WriteLine("7. Historial de Emergencia (teléfonos)");
                Console.WriteLine("0. Salir");

                opcion = LeerEntero("Seleccione opción: ", 0, 7);

                try
                {
                    switch (opcion)
                    {
                        case 1:
                            sistema.Registrar();
                            break;
                        case 2:
                            sistema.Consultar();
                            break;
                        case 3:
                            sistema.BuscarPorNombreApellido();
                            break;
                        case 4:
                            sistema.ListarPorTipo();
                            break;
                        case 5:
                            sistema.Reporte();
                            break;
                        case 6:
                            sistema.MoverResidente();
                            break;
                        case 7:
                            sistema.HistorialEmergencia();
                            break;
                        case 0:
                            Console.WriteLine("Saliendo...");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ocurrió un error: {ex.Message}");
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }

        private static int LeerEntero(string prompt, int min, int max)
        {
            int valor;
            do
            {
                Console.Write(prompt);
                var entrada = Console.ReadLine();
                if (!int.TryParse(entrada, out valor) || valor < min || valor > max)
                {
                    Console.WriteLine($"Entrada inválida. Introduzca un número entre {min} y {max}.");
                    continue;
                }
                return valor;
            } while (true);

            Console.WriteLine("Entrada inválida. Introduzca un número válido.");
        }
    }
}
