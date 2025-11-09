using System;

namespace QuanLyPhongKham.TestCases
{
    public class TestRegister
    {
        public static void Run()
        {
            Console.WriteLine("===== TEST REGISTER =====");
            Console.Write("Nhap username moi: ");
            string username = Console.ReadLine();
            Console.Write("Nhap password: ");
            string password = Console.ReadLine();
            Console.Write("Nhap lai password: ");
            string confirmPassword = Console.ReadLine();

            bool success = Register(username, password, confirmPassword);

            Console.WriteLine(success ? "Dang ky thanh cong!" : "Dang ky that bai!");
            Console.WriteLine("=========================");
        }

        private static bool Register(string username, string password, string confirmPassword)
        {
            if (string.IsNullOrEmpty(username) || password != confirmPassword)
                return false;
            return true;
        }
    }
}
