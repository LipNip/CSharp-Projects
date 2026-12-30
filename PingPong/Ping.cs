namespace PingPong
{
    public class Ping
    {
        public event EventHandler<PingPongEventArgs>? pingEvent;

        public void Send(PingPongEventArgs e)
        {
            pingEvent?.Invoke(this, e);
        }

        public void Print(object sender, PingPongEventArgs e)
        {
            Console.WriteLine(e.text);
        }
    }
}
