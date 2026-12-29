namespace SessionEvents
{
    public class SessionCompletedEventArgs : EventArgs
    {
        public SessionCompletedEventArgs(double averagePoint)
        {
            AveragePoint = averagePoint;
        }

        public double AveragePoint { get; }
    }
}