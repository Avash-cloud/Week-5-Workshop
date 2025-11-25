using System;

class Program
{
    static void Main()
    {
        ElectronicsStore store = new ElectronicsStore();

        Laptop l = new Laptop("Dell", 1200);
        Smartphone s = new Smartphone("Samsung", 800);

        store.AddDevice(l);
        store.AddDevice(s);

        store.ShowAllDeviceDetails();
    }
}
