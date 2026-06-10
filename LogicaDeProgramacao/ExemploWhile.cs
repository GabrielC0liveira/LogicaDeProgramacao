using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaDeProgramacao
{
    internal class ExemploWhile
    {
        public static void Main(String[] args)
        {
            int contadora = 0;
            while (contadora < 10) { 
            Console.WriteLine(contadora);
                contadora+=2;
            }
        }
    }
}
