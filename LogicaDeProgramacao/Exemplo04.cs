using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaDeProgramacao
{
    internal class Exemplo04
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Votação");
            Console.WriteLine("Digite sua idade: ");
            int idade = Convert.ToInt16(Console.ReadLine());
            if (idade > 18)
            {
                Console.WriteLine("Voto obrigatório");
            }
            else if (idade >=16 && idade < 18)
            {
                Console.WriteLine("Voto opicional");
            }
            else
            {
                Console.WriteLine("Não vota");
            }
        }
    }
}
