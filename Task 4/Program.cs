using System;

class Program
{
    static void Main()
    {
        Car2 car = new Car2();
        Bike2 bike = new Bike2();

        car.Display();
        car.StartEngine();
        car.StopEngine();

        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}
