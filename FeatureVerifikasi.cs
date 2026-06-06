using System;
using System.Linq;

namespace DeLFINA_App
{
    public class FeatureVerifikasi
    {
        public static void Verifikasi(User currentUser)
        {
            // DbC: Pre-condition
            if (currentUser == null || currentUser.Role != Role.Staff)
                throw new UnauthorizedAccessException("Hanya Staff CeLOE yang dapat melakukan verifikasi.");

            Console.WriteLine("\n=== VERIFIKASI PROPOSAL ===");
            var pendingProposals = DataStore<Proposal>.GetAll().Where(p => p.Status == "Diajukan").ToList();

            if (!pendingProposals.Any())
            {
                Console.WriteLine("Tidak ada proposal yang perlu diverifikasi.");
                return;
            }

            foreach (var p in pendingProposals)
                Console.WriteLine($"[{p.Id}] {p.Judul} (Oleh: {p.Dosen})");

            Console.Write("Masukkan ID Proposal yang akan direview: ");
            string id = Console.ReadLine();
            var target = pendingProposals.FirstOrDefault(p => p.Id == id);

            if (target != null)
            {
                Console.Write("Ubah status (Disetujui/Revisi): ");
                string status = Console.ReadLine();
                Console.Write("Tambahkan Catatan: ");
                string catatan = Console.ReadLine();

                target.Status = status;
                target.Catatan = string.IsNullOrWhiteSpace(catatan) ? "-" : catatan;
                Console.WriteLine("Status berhasil diperbarui!");
            }
            else
            {
                Console.WriteLine("ID Proposal tidak ditemukan.");
            }
        }
    }
}