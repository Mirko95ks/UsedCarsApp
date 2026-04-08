using System;
using System.Collections.Generic;
using System.Linq;

namespace UsedCarsApp.Models
{
    public class Oglasi
    {
        // Dodavanje oglasa
        public static void AddOglas(Auto auto)
        {
            using var db = new VozilaContext();
            db.Vozila.Add(auto);
            db.SaveChanges();
        }

        // Vraća samo oglase koji nisu obrisani
        public static List<Auto> GetOglas()
        {
            using var context = new VozilaContext();
            return context.Vozila
                          .Where(a => a.IsDeleted != 1)
                          .ToList();
        }

        // Vraća vozilo po ID-u
        public static Auto GetVozilo(int id)
        {
            using var context = new VozilaContext();
            return context.Vozila.FirstOrDefault(a => a.Id == id && a.IsDeleted != 1);
        }

        // 🔹 Soft delete – setuje IsDeleted = 1
        public static bool RemoveOglas(int id)
        {
            using var context = new VozilaContext();
            var oglas = context.Vozila.FirstOrDefault(a => a.Id == id);
            if (oglas == null)
                return false;

            oglas.IsDeleted = 1;   // markiraj kao obrisan
            context.SaveChanges();
            return true;
        }
    }
}
