using System;
using Lap5;

namespace Lap5
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var userManager = new UserManager();

            // Đăng ký người dùng mới
            try
            {
                bool registerResult = userManager.Register("testUser", "password123");
                Console.WriteLine($"Đăng ký testUser: {(registerResult ? "Thành công" : "Thất bại")}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Lỗi đăng ký: {ex.Message}");
            }

            // Đăng nhập với thông tin hợp lệ
            bool loginResult = userManager.Login("testUser", "password123");
            Console.WriteLine($"Đăng nhập testUser với mật khẩu đúng: {(loginResult ? "Thành công" : "Thất bại")}");

            // Đăng nhập với thông tin không hợp lệ
            loginResult = userManager.Login("testUser", "wrongPassword");
            Console.WriteLine($"Đăng nhập testUser với mật khẩu sai: {(loginResult ? "Thành công" : "Thất bại")}");

            // Đăng ký tên người dùng trùng lặp
            bool duplicateRegister = userManager.Register("testUser", "anotherPassword");
            Console.WriteLine($"Đăng ký lại testUser: {(duplicateRegister ? "Thành công" : "Thất bại")}");

            // Đăng ký tên người dùng phân biệt hoa thường
            bool caseRegister = userManager.Register("TestUser", "password123");
            Console.WriteLine($"Đăng ký TestUser (phân biệt hoa thường): {(caseRegister ? "Thành công" : "Thất bại")}");

            // Đăng nhập với người dùng chưa đăng ký
            bool unregisteredLogin = userManager.Login("unregisteredUser", "password123");
            Console.WriteLine($"Đăng nhập unregisteredUser: {(unregisteredLogin ? "Thành công" : "Thất bại")}");
        }
    }
}