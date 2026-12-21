using System;
using System.Collections.Generic;
using System.Text;

namespace _021_Events.Task2
{
    public class Ping
    {
        public event EventHandler<PingPongEventArgs> pingEvent;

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


/*
 
 



Клас (PingPongEvejnArgs) якийсь текст має одне поле єдине
 Клас (Pong) pongEvent типу івент хендлед <PingPongEvejnArgs>, метод send(PingPongEvejnArgs інвок передали поточний обєкн, другий параметр текст готове речення ), далі буде метод прінт який буде обробляти обджек сендер далі другий параметр  PingPongEvejnArgs e
 e витягуємо текст
ідентично клас пінг
 в менй програм обєк пігу пону і PingPongEvejnArgs 
з пінга витягнети івент підпишемо на понг прінт з понга витягнемо понг івент його прідпишете на це ппінт
пезцінечний цийк викликаємо якась пауза
 
 
 
 
 
 
 */