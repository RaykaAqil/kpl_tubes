using System;
using System.Collections.Generic;

namespace DeLFINA_App
{
    class Program
    {
        static void Main(string[] args)
        {
            SeedData.Initialize();
            User loggedInUser = null;

            while (loggedInUser == null)
            {
                loggedInUser = FeatureLogin.Login();
                if (loggedInUser == null)
                {
                    Console.WriteLine("Tekan sembarang tombol untuk coba lagi...");
                    Console.ReadKey();
                }
            }

            Console.WriteLine($"\nSelamat datang, {loggedInUser.Username}! (Role: {loggedInUser.Role})");

            // Teknik Konstruksi 2: Table-Driven Construction
            // Menghindari if-else berantai dengan me-mapping Role ke fungsi menu masing-masing
            var menuRouter = new Dictionary<Role, Action>
            {
                { Role.Dosen, () => ShowDosenMenu(loggedInUser) },
                { Role.Staff, () => ShowStaffMenu(loggedInUser) }
            };

            // Menjalankan menu sesuai role pengguna
            if (menuRouter.ContainsKey(loggedInUser.Role))
            {
                menuRouter[loggedInUser.Role].Invoke();
            }
        }

        static void ShowDosenMenu(User user)
        {
            while (true)
            {
                Console.WriteLine("\n-- Menu Dosen --");
                Console.WriteLine("1. Ajukan Proposal");
                Console.WriteLine("2. Monitoring Progress");
                Console.WriteLine("3. Keluar");
                Console.Write("Pilih: ");

                string pilihan = Console.ReadLine();
                if (pilihan == "1") FeaturePengajuan.Ajukan(user);
                else if (pilihan == "2") FeatureMonitoring.LihatProgress(user);
                else if (pilihan == "3") break;
            }
        }

        static void ShowStaffMenu(User user)
        {
            while (true)
            {
                Console.WriteLine("\n-- Menu Staff CeLOE --");
                Console.WriteLine("1. Verifikasi Proposal");
                Console.WriteLine("2. Monitoring Semua Progress");
                Console.WriteLine("3. Finalisasi & Arsip");
                Console.WriteLine("4. Keluar");
                Console.Write("Pilih: ");

                string pilihan = Console.ReadLine();
                if (pilihan == "1") FeatureVerifikasi.Verifikasi(user);
                else if (pilihan == "2") FeatureMonitoring.LihatProgress(user);
                else if (pilihan == "3") FeatureArsip.Arsipkan(user);
                else if (pilihan == "4") break;
            }
        }
    }
}