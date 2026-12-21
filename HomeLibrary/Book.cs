using System;
using System.Collections.Generic;
using System.Text;

namespace HomeLibrary
{
    public class Book
    {
        private string _name;
        private string _author;
        private string _genre;
        private int _year;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public string Author
        {
            get { return _author; }
            set { _author = value; }
        }
        public string Genre
        {
            get { return _genre; }
            set { _genre = value; }
        }
        public int Year
        {
            get { return _year; }
            set { _year = value; }
        }

        public Book() { }
        public Book(string name, string author, string genre, int year)
        {
            _name = name;
            _author = author;
            _genre = genre;
            _year = year;
        }

        public override string ToString()
        {
            return $"Name: {_name}\nAuthor: {_author}\nGenre: {_genre}\nYear: {_year}";
        }
    }
}