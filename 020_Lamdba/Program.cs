using _020_Lamdba.Task2;

namespace _020_Lamdba
{
    internal class Program
    {
        static void MyFindAll(int[] ints, MyPredicate<int> myPredicate)
        {
            foreach(int i in ints)
            {
                //myPredicate(i);
                if (myPredicate(i))
                {
                    Console.Write(i + " ");
                }
                
            }
        }

        static bool OnlyEven(int myInt)
        {
            return myInt % 2 == 0;    
        }

        static void Main(string[] args)
        {
            int[] ints = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            MyPredicate<int> myPredicate = new MyPredicate<int>(OnlyEven);

            MyFindAll(ints, myPredicate);   // далі я не знаю як вивести

            

            //MyDelegate myDelegate = null;
            ////myDelegate = Funk;
            ////myDelegate();

            ////myDelegate = delegate { Console.WriteLine("Hello"); };
            ////myDelegate();

            ////MyDelegateWithParams myDelegateWithParams = delegate(int a, int b) {  return a + b; };
            ////Console.WriteLine(myDelegateWithParams(1,6));

            ////---------------------- лямбда(анонімна) функція
            //Test(5, 6, delegate (int a, int b) { return a + b; });

            ////---------------------- лямбда оператор
            //Test(5,6, (a,b) => { return a + b; });

            ////---------------------- лямбда вираз
            //Test(5, 6, (a, b) => a + b);


            //static void Test(int a, int b, MyDelegateWithParams myDelegateWithParams)
            //{
            //    Console.WriteLine(myDelegateWithParams(a,b));
            //}

            //static void Funk()
            //{
            //    Console.WriteLine("Hello");
            //}
        }
    }
}