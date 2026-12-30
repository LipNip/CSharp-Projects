namespace PingPong
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ping ping = new Ping();
            Pong pong = new Pong();
            PingPongEventArgs eventArgs = new PingPongEventArgs();
            ping.pingEvent += pong.Print;
            pong.pongEvent += ping.Print;
            while (true)
            {
                eventArgs.text = "Ping received Pong";
                pong.Send(eventArgs);
                Thread.Sleep(100);

                eventArgs.text = "Pong received Ping";
                ping.Send(eventArgs);
                Thread.Sleep(100);
            }
        }
    }
}