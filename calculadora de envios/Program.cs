using System;
namespace CalculadoraDeEnvios
{
    class program
    {
        static void Main (string[] args)
        {
            double precio=0, zona, peso, cargo=0, desc = 0, total = 0;

            Console.WriteLine("Estas son las zonas disponibles:");
            Console.WriteLine("A=1");
            Console.WriteLine("B=2");
            Console.WriteLine("C=3");

            Console.WriteLine("Ingrese el peso de su paquete?");
           peso = double.Parse(Console.ReadLine());
            Console.WriteLine("A cual zona desea enviar su paquete?");
            zona= double.Parse(Console.ReadLine());

            switch (zona)
            {
                case 1:
                    precio = 50 * peso;
                    cargo = precio * 0.05;
                    total = precio + cargo;
                    if (peso>= 10)
                    {
                        desc = total * 0.10;
                    }
                    break;
                case 2:
                    precio = 75 * peso;
                    cargo = precio * 0.05;
                    total = precio + cargo;
                    if (peso >= 10)
                    {
                        desc = total * 0.10;
                    }
                    break;
                case 3:
                    precio = 100 * peso;
                    cargo = precio * 0.05;
                    total = precio + cargo;
                    if (peso >= 10)
                    {
                        desc = total * 0.10;
                    }
                    break;
                default:
                    Console.WriteLine("");
                    break;


          
            
            }
            Console.WriteLine("el costo base es:" + precio);
            Console.WriteLine("el cargo por seguro es:"+cargo);
            Console.WriteLine("Total a pagar:" + (total-desc) );
        }

    }
}
