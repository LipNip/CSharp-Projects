using System;
using System.Collections.Generic;
using System.Text;

namespace _019Delegates.Task1
{
    public delegate void MyAction<T>(T t);
    public class Student
    {
        public string FirstName, LastName;

        public Student(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }
    }
}
