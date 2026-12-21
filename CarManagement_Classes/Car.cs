using System;
using System.Collections.Generic;
using System.Text;

namespace CarManagement_Classes
{
    public partial class Car
    {
        //1.2	Реалізувати не менше п'яти приватних полів (різних типів), які представляють основні характеристики даного класу. 
        private string brand;
        private int year;
        private double engineVolume;
        private char category;
        private bool isElectric;

        //1.5	Створіть як мінімум два статичних поля  (різних типів), які представляють загальні характеристики об'єктів даного класу.  
        private static int totalCars;
        private static int totalElectricCars;
        private static double totalEngineVolume;

        //1.7	Створити статичний конструктор.
        static Car()
        {
            totalCars = totalElectricCars = 0;
            totalEngineVolume = 0;
        }

        //1.6	Обов'язковою вимогою є реалізація декількох перевантажених конструкторів, аргументи яких визначаються студентом, виходячи зі специфіки реалізованого класу, а також реалізація конструктора за замовчуванням.
        public Car(string brand, int year, double engineVolume, char category, bool isElectric)
        {
            this.brand = brand;
            this.year = year;
            this.engineVolume = engineVolume;
            this.category = category;
            this.isElectric = isElectric;
            if (isElectric) { totalElectricCars++; }
            totalCars++;
            totalEngineVolume += this.engineVolume;
        }

        public Car()
        {
            brand = "No brand";
            year = 0;
            engineVolume = 0;
            category = '-';
            isElectric = false;
            totalCars++;
        }

        public Car(string brand, int year, bool isElectric)
        {
            this.brand = brand;
            this.year = year;
            if (isElectric)
                this.engineVolume = 0.0;
            else
            {
                this.engineVolume = 1.6;    // найпопулярніший об'єм
                totalEngineVolume += 1.6;
            }
            this.category = 'B';
            this.isElectric = isElectric;
            if (isElectric) { totalElectricCars++; }
            totalCars++;
        }

        //1.3	Створіть принаймні три методи, управління класом і доступу до його приватних полів. 
        public string GetBrand()
        {
            return brand;
        }

        public void SetYear(int year)
        {
            if (year >= 1886)   // 1886 рік перший в світі автомобіль Benz Patent-Motorwagen
            {
                this.year = year;
            }
        }

        public void SetEngineVolume(double engineVolume)
        {
            if (engineVolume >= 0)
            {
                totalEngineVolume -= this.engineVolume;
                this.engineVolume = engineVolume;
                totalEngineVolume += this.engineVolume;
            }
        }

        //1.4	Створіть метод, до якого аргументи передаються за ссилкою. 
        public bool IsSameCar(Car otherCar)
        {
            if (otherCar == null) { return false; }
            return this.brand == otherCar.brand && this.year == otherCar.year && this.engineVolume == otherCar.engineVolume && this.category == otherCar.category && this.isElectric == otherCar.isElectric;
        }

        public override string ToString()
        {
            return $"Brand: {brand}\nYear: {year}\nEngine volume: {engineVolume}\nCategory: {category}\nIs Electric: {(isElectric ? "Yes" : "No")}";
        }
    }
}
