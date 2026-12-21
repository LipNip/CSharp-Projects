using System;
using System.Collections.Generic;
using System.Text;

namespace MediaPlayer
{
    public interface IPlayable
    {
        void Play();
        void Pause();
        void Stop();
    }
}
