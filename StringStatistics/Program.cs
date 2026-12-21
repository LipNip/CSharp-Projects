Console.Write("Enter text: ");
string str = Console.ReadLine();

Console.WriteLine(new string('-', 50));
Console.WriteLine(str);
Console.WriteLine(new string('-', 50));

void ShowStringStatistics(string str)
{
    int upperLetters = 0, lowerLetters = 0, digits = 0, whiteSpaces = 0;
    for (int i = 0; i < str.Length; i++)
    {
        char c = str[i];

        if (char.IsUpper(c))    // повертає bool
            upperLetters++;
        else if (char.IsLower(c))
            lowerLetters++;
        else if (char.IsDigit(c))
            digits++;
        else if (char.IsWhiteSpace(c))
            whiteSpaces++; 
    }
    int totalLetters = upperLetters + lowerLetters;

    Console.WriteLine($"Total symbols: {str.Length}");
    Console.WriteLine($"Total letters: {totalLetters}");
    Console.WriteLine($"Upper letters: {upperLetters}");
    Console.WriteLine($"Lower letters: {lowerLetters}");
    Console.WriteLine($"Digits: {digits}");
    Console.WriteLine($"Whitespaces: {whiteSpaces}");
}

ShowStringStatistics(str);