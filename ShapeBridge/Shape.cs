using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ShapeBridge
{
    public abstract class Shape
    {
        public LineStyle implementor;

        protected Shape()   // protected бо Клас Shape є абстрактним і створити його екземпляр через new Shape() неможливо
        {
            implementor = null;
        }
        protected Shape(LineStyle implementor)
        {
            this.implementor = implementor;
        }
        public abstract void Draw(ConsoleColor color);
    }
}
