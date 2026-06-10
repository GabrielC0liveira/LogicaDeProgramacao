using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaDeProgramacao
{
    internal class SubstrinExemplo
    {
        public static void Main(string[] args)
        {
            string saudacao = "Olá tudo bem";
            Console.WriteLine(saudacao[2]);

            string nome = "Gabriel Oliveira";
            Console.WriteLine(nome.IndexOf("G"));

        }
    }
}
