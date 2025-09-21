using System;
namespace SEM_5_EJERCICIO1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaracion de variables 
            double Precio_Producto, Precio_Final;
            int Cod_Descuento;
            //Entrada de datos
            Console.WriteLine("Bienvenidos a tiendas beba army :D");
            Console.WriteLine("Ingrese el precio del producto: ");
            Precio_Producto = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese su codigo de descuento: 1 = estudiante , 2 = empleado, 3 = cliente frecuente");
            Cod_Descuento = Convert.ToInt32(Console.ReadLine());

            switch (Cod_Descuento)
            {
                case 1: //estudiante 10%
                    Precio_Final = Precio_Producto - (Precio_Producto * 0.10);
                    Console.WriteLine("El precio final con descuento es: " + Precio_Final);
                    break;
                case 2: // empleado 15%
                    Precio_Final = Precio_Producto - (Precio_Producto * 0.15);
                    Console.WriteLine("El precio final con descuento es: " + Precio_Final);
                    break;
                case 3: // cliente frecuente 20%
                    Precio_Final = Precio_Producto - (Precio_Producto * 0.20);
                    Console.WriteLine("El precio final con descuento es: " + Precio_Final);
                    break;
                default:
                    Console.WriteLine("Codigo de descuento invalido");
                    break;
            }
            if (Precio_Producto >= 500) // si el precio es mayor o igual a 500 se aplica un descuento adicional del 5%
            {
                Precio_Final = Precio_Producto - (Precio_Producto * 0.05);
                Console.WriteLine("El precio final con descuento adicional es: {0:F2}", Precio_Final);
            }
            else
            {
                    Precio_Final = Precio_Producto; // si no se cumple la condicion el precio final es igual al precio del producto
            }
        }
    }
}

