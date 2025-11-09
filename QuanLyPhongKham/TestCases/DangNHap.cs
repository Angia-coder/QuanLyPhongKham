using System;

namespace QuanLyPhongKham.TestCases
{
    public class TestLogin
    {
        public static void Run()
        {
            Console.WriteLine("===== TEST LOGIN =====");
            Console.Write("Nhap username: ");
            string username = Console.ReadLine();
            Console.Write("Nhap password: ");
            string password = Console.ReadLine();

            bool success = Login(username, password);

            Console.WriteLine(success ? "Dang nhap thanh cong!" : "Dang nhap that bai!");
            Console.WriteLine("=====================");
        }

        private static bool Login(string username, string password)
        {
            // Gia lap du lieu user
            string userDB = "admin";
            string passDB = "123456";
            return username == userDB && password == passDB;
        }
    }
}
