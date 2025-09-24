using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T1_TallerPractico1
{
    internal class Program
    {
        static void Main(string[] args)
        /*Elaborar un algoritmo que sume los pares comprendidos entre 100 y 
        200 sin considerar el rango de números comprendidos entre 150 y 176*/
        {
            int suma = 0;  // Variable para acumular la suma

            // Recorremos los números entre 100 y 200
            for (int n = 100; n <= 200; n++)
            {
                // Verificar si el número es par
                if (n % 2 == 0)
                {
                    // Excluir el rango 150 a 176 (inclusive)
                    if (n < 150 || n > 176)
                    {
                        suma += n;  // Acumular en la suma
                    }
                }
            }

            // Mostrar resultado de la suma 
            Console.WriteLine("La suma de los números pares entre 100 y 200, excluyendo el rango 150 a 176, es: " + suma);

            // Esperar una tecla para cerrar la consola
            Console.ReadKey();



        }
    }
}
