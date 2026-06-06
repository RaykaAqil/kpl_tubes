using System;
using System.Collections.Generic;
using System.Linq;

namespace DeLFINA_App
{
    public enum Role { Dosen, Staff }

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }
    }

    public class Proposal
    {
        public string Id { get; set; }
        public string Judul { get; set; }
        public string Dosen { get; set; }
        public string Status { get; set; } // Diajukan, Disetujui, Revisi, Selesai, Diarsipkan
        public string Catatan { get; set; }
    }

    // Teknik Konstruksi 1: Parameterization / Generics
    public static class DataStore<T>
    {
        private static List<T> _data = new List<T>();

        public static void Add(T item)
        {
            // DbC: Pre-condition
            if (item == null) throw new ArgumentNullException(nameof(item), "Data tidak boleh null.");
            _data.Add(item);
        }

        public static List<T> GetAll() => _data;
    }

    public static class SeedData
    {
        public static void Initialize()
        {
            DataStore<User>.Add(new User { Username = "dosen1", Password = "123", Role = Role.Dosen });
            DataStore<User>.Add(new User { Username = "staff1", Password = "123", Role = Role.Staff });

            DataStore<Proposal>.Add(new Proposal { Id = "P01", Judul = "Kursus Struktur Data", Dosen = "dosen1", Status = "Diajukan", Catatan = "-" });
            DataStore<Proposal>.Add(new Proposal { Id = "P02", Judul = "Kursus Basis Data", Dosen = "dosen1", Status = "Diajukan", Catatan = "-" });
            DataStore<Proposal>.Add(new Proposal { Id = "P03", Judul = "Kursus Analisis Data", Dosen = "dosen1", Status = "Diajukan", Catatan = "-" });
        }
    }
}