using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaDeProgramacao
{
    internal class ExContinue
    {
        public static void Main(string[] args)
        {
            for (int contadora = 0; contadora < 10; contadora++)
            {
                if (contadora == 4)
                {
                    continue;
                }
                Console.WriteLine(contadora);
            }
        }
    }
}
