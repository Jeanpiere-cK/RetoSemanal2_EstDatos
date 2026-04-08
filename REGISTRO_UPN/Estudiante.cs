using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REGISTRO_UPN
{
    public class Estudiante
    {
        private Nodo primero = null;
        private string GenerarCorreo(string nombre)
        {
            string iniciales = "" + nombre[0];
            for (int i = 0; i < nombre.Length; i++)
            {
                if (nombre[i] == ' ' && i + 1 < nombre.Length)
                {
                    iniciales += nombre[i + 1];
                }
            }
            return iniciales.ToLower() + "@upn.pe";
        }
        public void RegistrarE()
        {
            Nodo nuevo = new Nodo();
            Random rnd = new Random();

            int cod = rnd.Next(1000, 9999);
            nuevo.Codigo = "N" + cod + "P";

            Console.WriteLine("Ingrese su nombre completo: ");
            nuevo.Nombres = Console.ReadLine();

            Console.WriteLine("Ingrese su edad: ");
            nuevo.Edad = int.Parse(Console.ReadLine());

            nuevo.Correo = GenerarCorreo(nuevo.Nombres);

            string[] cursos = { "MATEMÁTICA", "LENGUAJE", "HISTORIA" };
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("-- Notas de cursos " + cursos[i] + " --");
                for (int j = 0; j < 3; j++)
                {
                    Console.WriteLine(" Nota " + (j + 1) + " : ");
                    nuevo.notas[i, j] = double.Parse(Console.ReadLine());

                }
            }

            nuevo.siguiente = primero;
            primero = nuevo;

            Console.WriteLine("\n [✓] Alumno agregado correctamente ");

        }

        public void MostrarLista()
        {
            Nodo actual = primero;
            if (actual == null)
            {
                Console.WriteLine("La lista está vacia . . .");
                Console.ReadKey();
                return;
            }
            while (actual != null)
            {
                Console.WriteLine("  ===================================================================");
                Console.WriteLine("|| CODIGO : " + actual.Codigo + " | NOMBRES : " + actual.Nombres + " [" + actual.Edad + " años]");
                Console.WriteLine("|| CORREO : " + actual.Correo);
                Console.WriteLine("|| NOTAS: ");
                Console.WriteLine("|| MAT\tLEN\tHIS");

                for (int col = 0; col < 3; col++)
                {
                    Console.WriteLine("|| " + actual.notas[0, col] + "\t" + actual.notas[1, col] + "\t" + actual.notas[2, col] + "\n");
                }
                actual = actual.siguiente;
                Console.ReadKey();
            }
        }
    }
}
