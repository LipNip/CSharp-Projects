namespace SessionEvents
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] points = new double[10];

            Random rand = new Random();
            for (int i = 0; i < points.Length; i++)
            {

                points[i] = rand.Next(1, 13);
            }

            Student student = new Student("John", points);
            Parent parent = new Parent("Ann");

            Console.WriteLine($"{student.Name} average point: {student.CalculateAveragePoint(points)}");
            Console.Write($"{parent.Name} reaction: ");
            
            student.SessionCompleted += parent.ReactToSession;
            student.PassSession();
        }
    }
}