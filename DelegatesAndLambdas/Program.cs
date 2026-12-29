namespace DelegatesAndLambdas
{
    internal class Program
    {
        static void Calculate(double a, double b, Operation operation)
        {
            Console.WriteLine(operation(a, b));
        }

        static void CalculateSquare(double x, Square square)
        {
            Console.WriteLine($"Square of {x}: {square(x)}");
        }

        static void Main(string[] args)
        {
            //Завдання 1. Створіть анонімний метод, який приймає як параметри три цілих аргументи і повертає середнє арифметичне цих аргументів.
            Average average = delegate (int a, int b, int c)
            {
                return (a + b + c) / 3.0;
            };

            Console.WriteLine($"Average (8, 5, 3): {average(8, 5, 3)}");

            //Завдання 2. Створіть чотири лямбда оператора для виконання арифметичних дій: (Add – додавання, Sub – віднімання, Mul – множення, Div – діл). Кожен лямбда оператор повинен приймати два аргументи та повертати результат обчислення. Написати програму, яка виконуватиме арифметичні дії, вказані користувачем.
            Operation add = (a, b) => { return a + b; };
            Operation sub = (a, b) => { return a - b; };
            Operation mul = (a, b) => { return a * b; };
            Operation div = (a, b) => { return b == 0 ? throw new DivideByZeroException() : a / b; };

            Console.WriteLine();
            string operation;
            double a = 0, b = 0;
            do
            {
                Console.Write("Enter Operation (+ - * /): ");
                operation = Console.ReadLine();
                if (operation != "+" && operation != "-" && operation != "*" && operation != "/")
                {
                    Console.WriteLine("Only '+', '-', '*', '/'");
                }
                else
                {
                    Console.Write("Enter a: ");
                    a = double.Parse(Console.ReadLine());
                    Console.Write("Enter b: ");
                    b = double.Parse(Console.ReadLine());
                }

            } while (operation != "+" && operation != "-" && operation != "*" && operation != "/");

            Console.Write($"{a} {operation} {b} = ");
            switch (operation)
            {
                case "+":
                    Calculate(a, b, add);
                    break;
                case "-":
                    Calculate(a, b, sub);
                    break;
                case "*":
                    Calculate(a, b, mul);
                    break;
                case "/":
                    try
                    {
                        Calculate(a, b, div);
                    }
                    catch (DivideByZeroException e)
                    {
                        Console.WriteLine(e.Message);
                    }
                    break;
            }

            //Завдання 3. Створіть лямбда-вираз для виконання обчислення квадрата числа.
            Console.WriteLine();
            CalculateSquare(4, x => x * x);
        }
    }
}