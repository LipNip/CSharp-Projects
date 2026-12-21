namespace TrainStruct
{
    public struct Train
    {
        public string Destination, TrainNumber;
        public DateTime DepartureTime;

        public Train(string destination, string trainNumber, DateTime departureTime)
        {
            Destination = destination;
            TrainNumber = trainNumber;
            DepartureTime = departureTime;
        }
        public override string ToString()
        {
            return $"Train number: {TrainNumber} | Destination: {Destination} | Departure time: {DepartureTime}";
        }
    }
}