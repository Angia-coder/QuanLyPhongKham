using System;

namespace QuanLyPhongKham.TestCases
{
    public class TestAddPatient
    {
        public static void Run()
        {
            Console.WriteLine("===== TEST ADD PATIENT =====");
            Console.Write("Nhap ten benh nhan: ");
            string name = Console.ReadLine();
            Console.Write("Nhap tuoi: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Nhap gioi tinh: ");
            string gender = Console.ReadLine();

            bool success = AddPatient(name, age, gender);

            Console.WriteLine(success ? "Them benh nhan thanh cong!" : "Them that bai!");
            Console.WriteLine("============================");
        }

        private static bool AddPatient(string name, int age, string gender)
        {
            return !string.IsNullOrEmpty(name) && age > 0;
        }
    }
}
