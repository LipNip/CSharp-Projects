int a, b;

do
{
    Console.Write("Enter A: ");
    a = int.Parse(Console.ReadLine());
    Console.Write("Enter B: ");
    b = int.Parse(Console.ReadLine());

    if (a <= 0 || b <= 0)
    {
        Console.WriteLine("\nA and B must be positive (> 0)\n");
    }
    else if (a >= b)
    {
        Console.WriteLine("\nA must be < B\n");
    }

} while (a <= 0 || a >= b); // немає сенсу перевіряти b <= 0 бо якщо b <= 0 і a > 0 то спрацює умова a >= b

for (int i = a; i <= b; i++)
{
    for (int j = 0; j < i; j++)
    {
        Console.Write($"{i} ");   
    }
    Console.WriteLine();
}