using System;
using System.Linq;

namespace DeLFINA_App
{
    public class FeatureArsip
    {
        public static void Arsipkan(User currentUser)
        {
            // DbC: Pre-condition
            if (currentUser == null || currentUser.Role != Role.Staff)
                throw new UnauthorizedAccessException("Hanya Staff CeLOE yang dapat mengarsipkan.");

            Console.WriteLine("\n=== FINALISASI & ARSIP ===");
            var readyToArchive = DataStore<Proposal>.GetAll().Where(p => p.Status == "Selesai" || p.Status == "Disetujui").ToList();

            if (!readyToArchive.Any())
            {
                Console.WriteLine("Tidak ada proyek yang siap diarsipkan.");
                return;
            }

            foreach (var p in readyToArchive)
                Console.WriteLine($"[{p.Id}] {p.Judul} - Status: {p.Status}");

            Console.Write("Masukkan ID Proposal untuk diarsipkan: ");
            string id = Console.ReadLine();
            var target = readyToArchive.FirstOrDefault(p => p.Id == id);

            if (target != null)
            {
                target.Status = "Diarsipkan";
                Console.WriteLine($"Proposal '{target.Judul}' berhasil dimasukkan ke daftar arsip!");
            }
            else
            {
                Console.WriteLine("ID tidak valid.");
            }
        }
    }
}