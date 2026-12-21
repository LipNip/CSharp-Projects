using System;
using System.Collections.Generic;
using System.Text;

namespace HomeLibrary
{
    public class Library
    {
        private List<Book> _books = new List<Book>();
        
        public void AddBook(Book book)
        {
            if(book != null)    // перевірка чи є обєкт (чи передаємо обєкт)
            {
                _books.Add(book);
            }
        }
        public void RemoveBook(string name)
        {
            Book bookToRemove = _books.Find(b => b.Name == name);
            if (bookToRemove != null)
            {
                _books.Remove(bookToRemove);
            }
        }
        public List<Book> FindByName(string name)
        {
            return _books.FindAll(b => b.Name == name);
        }
        public List<Book> FindByAuthor(string author)
        {
            return _books.FindAll(b => b.Author == author);
        }
        public List<Book> FindByGenre(string genre)
        {
            return _books.FindAll(b => b.Genre == genre);
        }
        public List<Book> FindByYear(int year)
        {
            return _books.FindAll(b => b.Year == year);
        }
        public void PrintAllBooks()
        {
            foreach(Book book in _books)
            {
                Console.WriteLine(book + "\n");
            }
        }
    }
}
