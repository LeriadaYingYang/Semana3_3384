using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace s3_339
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Entrada(Declarar variable)


            string nombre;//nombre: Daniel Jara
            Console.Beep(1000, 500);
            int edad;//edad ; 23
            Console.Beep(1000, 700);
            double estatura;//estatura: 1.80
            Console.Beep(100, 1000);

            //Proceso (Logica)
            Console.WriteLine("Ingrese su nombre");nombre = Console.ReadLine();
            Console.WriteLine("Ingrese su edad");edad = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese su estatura");estatura = double.Parse(Console.ReadLine());
            int anionacimiento = 2025 - edad;

            //Salida (Mostrar los resultados)
            Console.WriteLine("Binvenido");
            Console.WriteLine(nombre + " Tu edad es: " + edad);
            Console.WriteLine("Tu naciste en el año: " + anionacimiento);



        }
    }
}
