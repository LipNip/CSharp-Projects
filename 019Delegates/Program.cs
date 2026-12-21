using _019Delegates.Task1;
using static _019Delegates.Task1.Student;

namespace _019Delegates
{
    internal class Program
    {
        static void MyForeach(Student[] students, MyAction<Student> myAction)
        {
            foreach (Student student in students)
            {
                myAction(student);
            }
        }

        static void FullNameUpper(Student student)
        {
            Console.WriteLine($"FirstName: {student.FirstName} | LastName: {student.LastName}".ToUpper());
        }

        static void Main(string[] args)
        {
            Student[] students = new Student[]{
                    new Student("Dillan", "Carr"),
                    new Student("Tayyibah", "Lesyk"),
                    new Student("Atlas", "Cortes"),
                    new Student("Johnathon", "Andrade"),
                    new Student("Ayah", "Mckee"),
                    new Student("Linda", "Coombes"),
                    new Student("Dexter", "Mathis"),
                    new Student("Stewart", "Riley"),
                    new Student("Krystian", "Odom")
                };

            MyAction<Student> myAction = new MyAction<Student>(FullNameUpper);
            MyForeach(students, myAction);
            //MyClass obj = new MyClass();
            //MyDelegate myDelegate = new MyDelegate(obj.Method);

            //myDelegate.Invoke();
            //myDelegate();

            //myDelegate = obj.Method1;
            //myDelegate();


            //MyClass obj = new MyClass();
            //MyDelegate myDelegate = null;

            //myDelegate = obj.Method;
            //myDelegate();

            //MyClass myClass = new MyClass();
            //Test(myClass.Method);
            //Test(myClass.Method1);

            //static void Test(MyDelegate myDelegate)
            //{
            //    myDelegate();
            //}

            //MyClass obj = new MyClass();
            //MyDelegate myDelegate = obj.Method;
            //myDelegate += obj.Method1;

            //myDelegate();

            //Console.WriteLine();
            //myDelegate -= obj.Method;
            //myDelegate();


        }
    }
}