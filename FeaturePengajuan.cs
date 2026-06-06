using System;

namespace DeLFINA_App
{
    public class FeaturePengajuan
    {
        public static void Ajukan(User currentUser)
        {
            // DbC: Pre-condition
            if (currentUser == null || currentUser.Role != Role.Dosen)
                throw new UnauthorizedAccessException("Hanya Dosen yang dapat mengajukan proposal.");

            Console.WriteLine("\n=== PENGAJUAN PROPOSAL BARU ===");
            Console.Write("Masukkan Judul Kursus: ");
            string judul = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(judul))
            {
                Console.WriteLine("Error: Judul tidak boleh kosong.");
                return;
            }

            string newId = "P0" + (DataStore<Proposal>.GetAll().Count + 1);
            var proposalBaru = new Proposal
            {
                Id = newId,
                Judul = judul,
                Dosen = currentUser.Username,
                Status = "Diajukan",
                Catatan = "-"
            };

            DataStore<Proposal>.Add(proposalBaru);
            Console.WriteLine($"Berhasil! Proposal '{judul}' berhasil diunggah.");
        }
    }
}