Console.Write("Enter text: ");
string str = Console.ReadLine();

void SearchWord(string str, string word)
{
    int index = str.IndexOf(word);  // IndexOf шукає перше входження символу або стрічки і повертає індекс, якщо нема -1
    if (index == -1)
    {
        Console.WriteLine($"Word \"{word}\" not found"); // тут я хочу вивести з "" \ - компілятор сприймає як звичайний символ а не кінець рядка
        return;
    }
    int count = 0;
    Console.Write("Positions: ");
    while(index != -1)
    {
        Console.Write(index + " ");
        count++;
        index = str.IndexOf(word, index + word.Length);
    }
    Console.WriteLine($"\nTotal count: {count}");
}

int menu()
{
    Console.WriteLine("0 - EXIT");
    Console.WriteLine("1 - SEARCH FOR A WORD");
    Console.WriteLine("2 - REPLACE A WORD WITH A NEW ONE");
    Console.WriteLine("3 - DELETE A WORD");
    Console.Write("ENTER CHOICE: ");

    int choice = int.Parse(Console.ReadLine());
    return choice;
}

string word, word2;

do
{
    Console.Clear(); // в С++ system("cls");

    Console.WriteLine($"Symbols: {str.Length}");
    Console.WriteLine(new string('-', 50));
    Console.WriteLine(str);
    Console.WriteLine(new string('-', 50));

    int choice = menu();

    if (choice == 0) break; //  if (!choice) break;     ! писати не можна, працює тільки з bool, не можна застосовувати до чисел

    switch (choice)
    {
        case 1:
            Console.Write("Enter word to search: ");
            word = Console.ReadLine();
            SearchWord(str, word);
            Console.Write("\nPress Enter to continue...");
            Console.ReadLine();
            break;
        case 2:
            Console.Write("Enter word to replace: ");
            word = Console.ReadLine();
            Console.Write("Enter new word: ");
            word2 = Console.ReadLine();
            str = str.Replace(word, word2);
            break;
        case 3:
            Console.Write("Enter word to delete: ");
            word = Console.ReadLine();
            str = str.Replace(word, "").Replace("  ", " ");
            break;
    }
} while (true);