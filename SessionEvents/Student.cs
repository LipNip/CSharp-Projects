namespace SessionEvents
{
    public class Student
    {
        public event EventHandler<SessionCompletedEventArgs>? SessionCompleted;
        public Student(string name, double[] points)
        {
            Name = name;
            Points = points;
        }

        public string Name { get; set; }
        public double[] Points { get; set; }
        public double AveragePoint => CalculateAveragePoint(Points);

        public double CalculateAveragePoint(double[] Points)
        {
            double res = 0;
            for (int i = 0; i < Points.Length; i++)
            {
                res += Points[i];
            }
            return res / Points.Length;
        }

        public void PassSession()
        {
            SessionCompleted?.Invoke(this, new SessionCompletedEventArgs(AveragePoint));
        }
    }
}
