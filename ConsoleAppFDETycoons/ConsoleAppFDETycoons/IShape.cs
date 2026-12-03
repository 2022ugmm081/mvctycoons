using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    public interface IShape
    {
        int Area();
    }
    public class Rectangle_ : IShape
    {
        public int Width { get; }
        public int Height { get; }
        public Rectangle_(int width, int height)
        {
            this.Width = width;
            this.Height = height;
        }
        public int Area()
        {
            return Width * Height;
        }
    }
    public class Square_ : IShape
    {
        public int Side { get; }
        public Square_(int side)
        {
            this.Side = side;
        }
        public int Area()
        {
            return Side * Side;
        }
    }
}
