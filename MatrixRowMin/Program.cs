const int rows = 7, cols = 8;
int[,] arr = new int[rows, cols];

Random random = new Random();
for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < cols; j++)
    {
        arr[i, j] = random.Next(-100, 101); //[minValue, maxValue)
        Console.Write(String.Format("{0,5}", arr[i, j]));
    }
    Console.WriteLine();
}
Console.WriteLine();

for (int i = 0; i < rows; i++)
{
    int min = arr[i, 0];
    for (int j = 1; j < cols; j++)
    {
        if (arr[i,j] < min)
        {
            min = arr[i,j];
        }
    }
    Console.WriteLine($"Row: {i} Min: {min}");
}