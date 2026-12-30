using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prac1
{
    class Program
    {
        static void Main(string[] args)
        {
            int No;

            Console.WriteLine("Please Enter No=");
            No = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= No; i++)
            {
                Console.Write("{0}\t", i);
            }

            Console.ReadKey();
        }
    }
}
