using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaDeProgramacao
{
    internal class ExemploDoWhile
    {
        public static void Main(String[] args)
        {
            int contadora = 0;
            do
            {
                Console.WriteLine(contadora);
                contadora++;
            } 
            while (contadora < 10);
        }
    }
}
