namespace TrainStruct
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Train[] trains = new Train[8];
                for (int i = 0; i < trains.Length; i++)
                {
                    Console.WriteLine($"\nTrain #{i + 1}");

                    Console.Write("Train number: ");
                    string trainNumber = Console.ReadLine();

                    Console.Write("Destination: ");
                    string destination = Console.ReadLine();

                    Console.Write("Departure time: ");
                    DateTime departureTime = DateTime.Parse(Console.ReadLine());

                    trains[i] = new Train(destination, trainNumber, departureTime);
                }
                Console.Write("\nEnter the train number to search: ");
                string searchNumber = Console.ReadLine();

                bool found = false;
                foreach (Train train in trains)
                {
                    if (train.TrainNumber == searchNumber)
                    {
                        Console.WriteLine($"Train found: {train}");
                        found = true;
                    }
                }
                if (!found) Console.WriteLine("Train not found");
            }
            catch (Exception ex)     //Спрацює, якщо некоректно введено час
            {
                Console.WriteLine("\nError: " + ex.Message);
            }
        }
    }
}
