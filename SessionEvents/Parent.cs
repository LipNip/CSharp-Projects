namespace SessionEvents
{
    public class Parent
    {
        public Parent(string name)
        {
            Name = name;
        }

        public string Name { get; set; }

        public void ReactToSession(object? sender, SessionCompletedEventArgs e)
        {
            if(e.AveragePoint < 7)
            {
                Console.WriteLine("Scolds the student");
            }else if(e.AveragePoint < 9)
            {
                Console.WriteLine("Praises the student");
            }
            else
            {
                Console.WriteLine("Gives pocket money");
            }
        }
    }
}
