using System;
using System.Collections.Generic;
using System.Text;

namespace _021_Events.Task2
{
    public class Pong
    {
        public event EventHandler<PingPongEventArgs> pongEvent;
        public void Send(PingPongEventArgs e)
        {
            pongEvent?.Invoke(this, e);
        }
        public void Print(object sender, PingPongEventArgs e)
        {
            Console.WriteLine(e.text);
        }
    }
}
