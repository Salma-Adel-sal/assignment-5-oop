using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_5_oop.Q1
{
    internal interface IRectangle : IShape
    {
        public int Length { get; set; }
        public int Width { get; set; }
    }
}
