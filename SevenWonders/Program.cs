//Створіть додатковий клас, що містить точку входу, в якому виведіть інформацію про всі чудеса світу. 
// Ми вже перебуваємо неявно в класі Program, а точка входу це початок програми тобто неявний static void Main(string[] args)
// Щоб в Visual Studio побачити це неявне створення при створення проекту натискаємо галочку Do not use top-level statements

using WondersOfTheWorld;

GreatPyramidOfGiza pyramid = new GreatPyramidOfGiza();
HangingGardensOfBabylon gardens = new HangingGardensOfBabylon();
StatueOfZeus zeus = new StatueOfZeus();
TempleOfArtemis temple = new TempleOfArtemis();
MausoleumAtHalicarnassus mausoleum = new MausoleumAtHalicarnassus();
ColossusOfRhodes colossus = new ColossusOfRhodes();
LighthouseOfAlexandria lighthouse = new LighthouseOfAlexandria();

// Під кожне чудо свій колір
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("1. " + pyramid.Description() + "\n");

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("2. " + gardens.Description() + "\n");

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("3. " + zeus.Description() + "\n");

Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("4. " + temple.Description() + "\n");

Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("5. " + mausoleum.Description() + "\n");

Console.ForegroundColor = ConsoleColor.DarkYellow;
Console.WriteLine("6. " + colossus.Description() + "\n");

Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("7. " + lighthouse.Description() + "\n");

Console.ResetColor(); // Щоб текст в кінці не був червоний