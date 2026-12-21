using _021_Events.Task1;
using _021_Events.Task2;

namespace _021_Events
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
            //BuyEventArgs eventArgs = new BuyEventArgs { Age = 10 };
            //Person adult = new Person("John", 21);
            //Person minor = new Person("Max", 16);
            //Shop shop = new Shop("ATB");
            //adult.BuyEvent += shop.SellCigarettes;
            //minor.BuyEvent += shop.SellCigarettes;

            //adult.TryBuyCigarettes(eventArgs);
            //minor.TryBuyCigarettes(eventArgs);


            //Person adult = new Person("John", 21);
            //Person minor = new Person("Max", 16);

            //Shop shop = new Shop("ATB");


            //adult.BuyCigarettes += shop.SellCigarettes;
            //minor.BuyCigarettes += shop.SellCigarettes;


            //adult.TryBuyCigarettes();
            //minor.TryBuyCigarettes();

            //Counter counter = new Counter();
            //Handler1 handler1 = new Handler1();
            //Handler2 handler2 = new Handler2();

            ////counter.eventCount += handler1.Message;
            ////counter.eventCount += handler2.Message;

            //counter.Count();

        }
    }
}
