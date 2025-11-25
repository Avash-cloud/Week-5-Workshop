using System;

class Program
{
    static void Main()
    {
        Printer p = new Printer();
        p.Print("Hello");
        p.Print(10);
        p.Print("Repeat", 3);

        Teacher nt = new NepaliTeacher();
        nt.Teaching();
        nt.SalaryInfo();

        Teacher et = new EnglishTeacher();
        et.Teaching();
        et.SalaryInfo();
    }
}
