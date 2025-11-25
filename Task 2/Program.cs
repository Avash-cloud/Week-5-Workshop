using System;

class Program
{
    static void Main()
    {
        Car car = new Car();
        car.Brand = "Toyota";
        car.Speed = 150;
        car.Seats = 4;

        car.Start();
        car.DisplayInfo();
        car.Stop();

        Motorcycle m = new Motorcycle();
        m.Brand = "Honda";
        m.Speed = 120;
        m.HasCarrier = true;

        m.Start();
        m.DisplayInfo();
        m.Stop();
    }
}
