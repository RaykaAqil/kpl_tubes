using System;
using System.Linq;

namespace DeLFINA_App
{
    public class FeatureLogin
    {
        public static User Login()
        {
            Console.Clear();
            Console.WriteLine("=== SISTEM SSO TELKOM UNIVERSITY ===");
            Console.Write("Username : ");
            string username = Console.ReadLine();
            Console.Write("Password : ");
            string password = Console.ReadLine();

            // DbC: Pre-condition check
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Error: Username dan Password tidak boleh kosong!");
                return null;
            }

            var user = DataStore<User>.GetAll().FirstOrDefault(u => u.Username == username && u.Password == password);

            // DbC: Post-condition (Validasi kembalian)
            if (user == null)
            {
                Console.WriteLine("Login gagal. Kredensial salah.");
            }
            return user; // Bisa null jika gagal, handled di main
        }
    }
}