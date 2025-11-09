using System;

namespace QuanLyPhongKham.TestCases
{
    public class TestPayment
    {
        public static void Run()
        {
            Console.WriteLine("===== TEST PAYMENT =====");
            Console.Write("Nhap ma benh nhan: ");
            int patientId = int.Parse(Console.ReadLine());
            Console.Write("Nhap so tien thanh toan: ");
            decimal amount = decimal.Parse(Console.ReadLine());

            bool success = MakePayment(patientId, amount);

            Console.WriteLine(success ? "Thanh toan thanh cong!" : "Thanh toan that bai!");
            Console.WriteLine("=========================");
        }

        private static bool MakePayment(int patientId, decimal amount)
        {
            return patientId > 0 && amount > 0;
        }
    }
}
