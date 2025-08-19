using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class child : Parent 
    {


        public sealed override int Salary
        {
            get { return Salary; } 
            set { Salary = value + 2000;  }
        }
        public sealed override void print()
        {
            Console.WriteLine( " iam child ");
        }


    }
}
