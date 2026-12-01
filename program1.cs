using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CsharpVS
{
    internal class program1 {
        public void Run()
        {
            void Change(ref int x)
            {
                x = x + 5;
            }

            int a = 10;

            Change(ref a);

            Console.WriteLine(a);
        }
    }
}