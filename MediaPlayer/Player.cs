using System;
using System.Collections.Generic;
using System.Text;

namespace MediaPlayer
{
    public class Player : IPlayable, IRecodable
    {
        public void Play()
        {
            Console.WriteLine("Playback started.");
        }
        void IPlayable.Pause()
        {
            Console.WriteLine("Playback paused.");
        }
        void IPlayable.Stop()
        {
            Console.WriteLine("Playback stopped.");
        }

        public void Record()
        {
            Console.WriteLine("Recording started.");
        }
        void IRecodable.Pause()
        {
            Console.WriteLine("Recording paused.");
        }
        void IRecodable.Stop()
        {
            Console.WriteLine("Recording stopped.");
        }
    }
}
