namespace MediaPlayer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player();

            Console.WriteLine("Playback");
            IPlayable playable = player;    // Можна писати без as IPlayable
            playable.Play();
            playable.Pause();
            playable.Stop();

            Console.WriteLine("\nRecording");
            IRecodable recodable = player;
            recodable.Record();
            recodable.Pause();
            recodable.Stop();
        }
    }
}
