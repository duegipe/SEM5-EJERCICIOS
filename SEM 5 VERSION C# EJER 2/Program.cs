using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEM_5_EJER_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //DECLARACION DE VARIABLES
            int nota;
            //Entrada de datos y validacion
            Console.WriteLine("Bienvidos al colegio sideral carrion");
            Console.WriteLine("Ingrese la nota del estudiante(0 - 20): ");
               nota = Convert.ToInt32(Console.ReadLine());
            if (nota <= 10)
            {
                Console.WriteLine("El estudiante está Reprobado");
            }
            else
            {
            if (nota <= 13)
            {
                Console.WriteLine("El estudiante es Regular");
            }
            else
            {
            if (nota <= 17)
            {
                 Console.WriteLine("El estudiante es Bueno");
            }
             else
            {
            if (nota <= 20)
            {
                 Console.WriteLine("El estudiante es Excelente");
            }
            else
            {
                Console.WriteLine("Error, la nota debe estar entre 0 y 20");
            }
            }
            if (nota >= 14)
            {
                Console.WriteLine("Buen desempeño con \r\n nota par");
            }
                    
            else
                    { 
                        if (nota <= 11)
                        {
                            Console.WriteLine("“Necesita reforzar");
                        }
                        
                    }
                    double raiz = Math.Sqrt(nota);
                    Console.WriteLine("Raíz cuadrada: {0:F1}", raiz);
                   
                    Console.WriteLine($"Raíz cuadrada: {raiz:F1}");

                    double cubo = Math.Pow(nota, 3);
                    Console.WriteLine("Potencia al cubo: {0}", cubo);
                }
            }
        }
    }
}


