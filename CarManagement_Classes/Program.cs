//1.8	Створіть масив (не менше 5 елементів) об'єктів згенерованого класу. 
using CarManagement_Classes;

Car[] cars = new Car[5];
cars[0] = new Car();
cars[1] = new Car("Tesla Roadster", 2026, 0.0, 'S', true);
cars[2] = new Car("Porsche Mission X", 2026, 0.0, 'S', true);
cars[3] = new Car("Koenigsegg Jesko Absolut", 2026, 5.0, 'S', false);
cars[4] = new Car("Porsche 911 Turbo S", 2026, 3.6, 'S', true);

Console.ForegroundColor = ConsoleColor.Cyan;
for (int i = 0; i < cars.Length; i++)
    Console.WriteLine(cars[i] + "\n--------------------------------------\n");

Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine($"Total cars: {Car.GetTotalCars()}\nTotal electric cars: {Car.GetTotalElectricCars()}\nTotal engine volume: {Car.GetTotalEngineVolume()}");

Console.WriteLine(cars[1].IsSameCar(cars[3]));

Console.ResetColor();