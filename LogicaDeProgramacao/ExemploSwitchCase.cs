using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaDeProgramacao
{
    internal class ExemploSwitchCase
    {
        public static void Main(String[] args) { 
        Console.WriteLine("Exemplo Switch Case");
        Console.WriteLine("Digite um valor: ");
            int numero = Convert.ToInt16(Console.ReadLine());
            switch (numero) {
                case 1:
                    Console.WriteLine("Domingo");
                    break;
                case 2:
                    Console.WriteLine("Segunda");
                    break;
                case 3:
                    Console.WriteLine("Terça");
                    break;
                case 4:
                    Console.WriteLine("Quarta");
                    break;
                case 5:
                    Console.WriteLine("Quinta");
                    break;
                case 6:
                    Console.WriteLine("Sexta");
                    break;
                case 7:
                    Console.WriteLine("Sábado");
                    break;
                default:
                    Console.WriteLine("Dia inexistente");
                    break;

            }
        }
    }
}
