using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using REGISTRO_UPN;

namespace Ejecución
{
    public class Program
    {
        static void Main(string[] args)
        {
            Estudiante Lista = new Estudiante();
            int op = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("==== SISTEMA DE REGISTRO UPN ====");
                Console.WriteLine("1. Registrar un nuevo estudiante");
                Console.WriteLine("2. Ver lista de estudiantes");
                Console.WriteLine("3.Salir");
                Console.WriteLine("Seleccione una opción . . . ");
                if (int.TryParse(Console.ReadLine(), out op))
                {
                    switch (op)
                    {
                        case 1:
                            Lista.RegistrarE();
                            break;
                        case 2:
                            Lista.MostrarLista();
                            break;
                        case 3:
                            Console.WriteLine("Saliendo . . .");

                            break;
                        default:
                            Console.WriteLine("Ingrese una opción correcta");

                            break;
                    }
                }
            } while (op != 3);

            Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
