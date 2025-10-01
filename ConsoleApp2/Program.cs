using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace jp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("ingrese N° de intentos:");
            int intentos= int.Parse(Console.ReadLine());//intentos= 3
            int contador = 0;//i++
            Random R = new Random();
            int aleatorio = R.Next(1,10);// aleatorio=6
            Console.WriteLine("N° aleatorio GENERADO!");
            do
            {
                Console.WriteLine("ingrese el N°");
                int NumeroAdivinado = int.Parse(Console.ReadLine());//NumerooAdivinado
                if (aleatorio==NumeroAdivinado)//6==6 adivine
                {
                    for (int i = 0; i < 5; i++) { 
                        Console.Beep(1000,500);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine("adivinaste!");
                    Console.ResetColor();//valores predeterminados
                    Thread.Sleep(1000);
                    Console.Clear();//limpia los valores de la consola
                    Console.Beep(1300, 700);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine("adivinaste");
                    Console.ResetColor();//valores predeterminados
                    Thread.Sleep(1000);
                    Console.Clear();//limpia los valores de la consola
                    }
                    
                  
                    break;//romper , el bucle x mas quen la condicion aun sea TRUE
                }
                else//no adivino ;(
                {
                    Console.WriteLine("sigue intentando");
                    //aleatorio= 8   adivinar= 3 completar
                }
                    contador++;
            } while (contador<intentos);//3<3 
            Console.WriteLine("El N° generado fue: " + aleatorio);

        }
    }
}
