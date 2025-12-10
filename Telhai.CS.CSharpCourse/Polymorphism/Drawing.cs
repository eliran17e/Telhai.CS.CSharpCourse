using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telhai.CS.CSharpCourse.Polymorphism
{
    public class Drawing
    { 
        private static int counter = 0;
        protected int id;
        public Drawing()
        {
            id = ++counter;
        }
        public virtual double Area()
        {
            return 0;
        }
        public override string ToString()
        {
            return $"Drawing {id}";
        }

    }
    public class Rectangle : Drawing
    {
        private string name;
        public double Height { get; set; }
        public double Width { get; set; }
        public Rectangle(double height, double width)
        {
            Height = height;
            Width = width;
            name = "Rectangle";
        }
        public override double Area()
        {
            return Height * Width;
        }
        public override string ToString()
        {
            return $"area: {this.Area()} + name: {this.name} + id: {id} ";

        }
    }
    public class Square : Drawing
    {
        private string name;
        public double Side { get; set; }
        public Square(double side)
        {
            Side = side;
            name = "Square";
        }
        public override double Area()
        {
            return Side * Side;
        }
        public override string ToString()
        {
            return $"area: {this.Area()} + name: {this.name} + id: {id} ";

        }
    }

}
