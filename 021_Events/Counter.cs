using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Text;

namespace _021_Events
{
    public class Counter
    {
        public event MyDelegate eventCount;
        public void Count()
        {
            for (int i = 0; i < 100; i++)
            {
                Thread.Sleep(100);
                Console.WriteLine(i);
                if(i == 10)
                {
                    //if (eventCount != null)
                    //{
                    //    eventCount();
                    //}
                    eventCount?.Invoke();
                    
                }
            }
        }
    }
}
