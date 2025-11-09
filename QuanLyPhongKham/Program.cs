using QuanLyPhongKham.TestCases;
using System;

class Program
{
    static void Main(string[] args)
    {
        TestLogin.Run();
        TestRegister.Run();
        TestAddPatient.Run();
        TestAddDoctor.Run();
        TestPayment.Run();

        Console.WriteLine("Tat ca cac test case da chay xong.");
        Console.ReadLine();
    }
}
