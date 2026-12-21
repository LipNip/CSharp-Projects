using System.Text;

namespace DocumentWorkerApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8; //Фіксить проблему коли замість "і" пише "?"

            const string ProKey = "pro123";
            const string ExpKey = "exp456";

            Console.Write("Введіть ключ доступу (Enter, щоб пропустити): ");
            string key = Console.ReadLine();

            DocumentWorker worker;

            if (key == ProKey)
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine("Pro Access");
                Console.WriteLine("------------------------------");
                worker = new ProDocumentWorker();
            }
            else if (key == ExpKey)
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine("Expert Access");
                Console.WriteLine("------------------------------");
                worker = new ExpertDocumentWorker();
            }
            else
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine("Default Access");
                Console.WriteLine("------------------------------");
                worker = new DocumentWorker();
            }
            Console.WriteLine();
            worker.OpenDocument();
            worker.EditDocument();
            worker.SaveDocument();
        }
    }
}