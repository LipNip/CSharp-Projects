using HomeLibrary;

Library library = new Library();

// Написати програму, яка демонструє всі розроблені елементи класу.

Book book1 = new Book();
book1.Name = "Steve Jobs";
book1.Author = "Walter Isaacson";
book1.Genre = "Biography";
book1.Year = 2011;

Console.WriteLine($"Name: {book1.Name} | Author: {book1.Author} | Genre: {book1.Genre} | Year: {book1.Year}");  // вивід через властивість get 
Console.WriteLine("---------------------");


library.AddBook(book1);
library.AddBook(new Book("Masters of Doom", "David Kushner", "Non-fiction", 2003));
library.AddBook(new Book("Hatching Twitter", "Nick Bilton", "Non-fiction", 2013));

Console.WriteLine("\nAll books in library");
Console.WriteLine("---------------------");
library.PrintAllBooks();
Console.WriteLine("---------------------\n");

Console.WriteLine("Search by name Steve Jobs");
Console.WriteLine("---------------------");
foreach (Book book in library.FindByName("Steve Jobs"))   // .FindAll в List повератє новий List, foreach пройдеться і виведе все що є в цьому списку
{
    Console.WriteLine(book);
}
Console.WriteLine("---------------------");

Console.WriteLine("\nSearch by author Nick Bilton");
Console.WriteLine("---------------------");
foreach (Book book in library.FindByAuthor("Nick Bilton"))
{
    Console.WriteLine(book);
}
Console.WriteLine("---------------------");

Console.WriteLine("\nSearch by genre Non-fiction");
Console.WriteLine("---------------------");
foreach (Book book in library.FindByGenre("Non-fiction"))
{
    Console.WriteLine(book);
}
Console.WriteLine("---------------------");

Console.WriteLine("\nSearch by year 2003");
Console.WriteLine("---------------------");
foreach (Book book in library.FindByYear(2003))
{
    Console.WriteLine(book);
}
Console.WriteLine("---------------------");

library.RemoveBook("Masters of Doom");
Console.WriteLine("\nAll books in library (Remove Masters of Doom)");
Console.WriteLine("---------------------");
library.PrintAllBooks();
Console.WriteLine("---------------------");