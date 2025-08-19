using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal static  class Utility
    {


      

     


        static Utility ()
        {
            pi = 10;
            Console.WriteLine("hello");
        }



        private static readonly double pi = 3.14;



    public static  double Pi
        {
            get { return pi; }
            
                 
        }




        public static double calcarea(double radious)
        {
            return pi * radious * radious;
        }




        public static  double metertocm ( double value)
        {
            return value * 100; 
        }



    }





     // class test : Utility  invalid 
}
