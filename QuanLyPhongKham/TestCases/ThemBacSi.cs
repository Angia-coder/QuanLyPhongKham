using System;

namespace QuanLyPhongKham.TestCases
{
    public class TestAddDoctor
    {
        public static void Run()
        {
            Console.WriteLine("===== TEST ADD DOCTOR =====");
            Console.Write("Nhap ten bac si: ");
            string name = Console.ReadLine();
            Console.Write("Nhap chuyen khoa: ");
            string specialty = Console.ReadLine();

            bool success = AddDoctor(name, specialty);

            Console.WriteLine(success ? "Them bac si thanh cong!" : "Them that bai!");
            Console.WriteLine("============================");
        }

        private static bool AddDoctor(string name, string specialty)
        {
            return !string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(specialty);
        }
    }
}
