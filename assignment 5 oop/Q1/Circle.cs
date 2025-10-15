using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_5_oop.Q1
{
    internal class Circle : ICircle
    {
        public double Radious { get; set ; }
        public double Area { get ; set ; }

        public void DisPlayInfo()
        {
            Area =  Math.PI * Radious * Radious;
            Console.WriteLine($"Area ={Area}");
        }
    }
}
