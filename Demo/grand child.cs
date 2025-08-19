using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class grand_child : child 

    {



        public override int Salary { get { return Salary; } set { Salary = value; } } 
        public new void print()
        {
            Console.WriteLine(" iam grand ");
        }
    }
}
