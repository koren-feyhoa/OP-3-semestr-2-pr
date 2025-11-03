using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic;

namespace MakeBd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Logic logic = new Logic();

            logic.AddStudent("khb", "jhbjvg", "jhb");
            Console.ReadKey();
        }
    }
}
