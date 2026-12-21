using System;
using System.Collections.Generic;
using System.Text;

namespace CarManagement_Classes
{
    //1.9	Створіть додатковий метод для цього класу в іншому файлі, використовуючи часткове ключове слово partial.
    public partial class Car
    {
        public static int GetTotalCars()
        {
            return totalCars;
        }
        public static int GetTotalElectricCars()
        {
            return totalElectricCars;
        }
        public static double GetTotalEngineVolume()
        {
            return totalEngineVolume;
        }
    }
}
