using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_5_oop.Q1
{
    internal class Rectangle : IRectangle
    {
        public int Length { get ; set; }
        public int Width { get ; set ; }
        public double Area { get ; set ; }

        public void DisPlayInfo()
        {
          Area = Length * Width;
            Console.WriteLine($"Area = {Area}");
        }
    }
}
