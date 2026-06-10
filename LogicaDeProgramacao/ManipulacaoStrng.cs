using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaDeProgramacao
{
    internal class ManipulacaoStrng
    {
        public static void Main(String[] args)
        {
            string primeiroNome = "Gabriel";
            string segundoNome = "Cavalcante";
            string nomeCompleto = primeiroNome + " " + segundoNome;
            Console.WriteLine(nomeCompleto);

            string name = string.Concat(primeiroNome , segundoNome);
            Console.WriteLine(name);

            int numero1 = 10;
            int numero2 = 20;
            int resultado = numero1 + numero2;
            Console.WriteLine(resultado);

            string numero3 = "10";
            string numero4 = "20";
            string resultado2 = numero3 + numero4;
            Console.WriteLine(resultado2);
        }
    }
}
