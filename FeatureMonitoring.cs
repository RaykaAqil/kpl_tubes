using System;
using System.Linq;

namespace DeLFINA_App
{
    public class FeatureMonitoring
    {
        public static void LihatProgress(User currentUser)
        {
            // DbC: Pre-condition
            if (currentUser == null) throw new ArgumentNullException(nameof(currentUser));

            Console.WriteLine("\n=== MONITORING PROGRESS ===");

            var listProposal = currentUser.Role == Role.Dosen
                ? DataStore<Proposal>.GetAll().Where(p => p.Dosen == currentUser.Username).ToList()
                : DataStore<Proposal>.GetAll();

            if (!listProposal.Any())
            {
                Console.WriteLine("Belum ada data proposal.");
                return;
            }

            Console.WriteLine("{0,-5} | {1,-25} | {2,-12} | {3}", "ID", "Judul", "Status", "Catatan");
            Console.WriteLine(new string('-', 60));
            foreach (var p in listProposal)
            {
                Console.WriteLine("{0,-5} | {1,-25} | {2,-12} | {3}", p.Id, p.Judul, p.Status, p.Catatan);
            }
        }
    }
}