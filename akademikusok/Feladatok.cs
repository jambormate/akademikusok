using akademikusok;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace akademikusok
{
    internal class Feladatok
    {
        List<Tagsag> lista;

        public Feladatok()
        {
            Adatbazis a = new();
            lista = a.Feltolt();
        }

        public void F2jelenleg()
        {
            var query = lista
                .Where(t => t.Tag.Elhunyt == null)
                .GroupBy(t => t.Tag.Id)
                .Select(g => g.First().Tag)
                .OrderBy(t => t.Nev);

            Console.WriteLine("2. feladat: Jelenleg élő akadémikusok:");

            foreach (var item in query)
            {
                Console.WriteLine(item.Nev);
            }
        }

        public void F3mas()
        {
            var query = lista
                .Where(t => (t.Tipus == "r" || t.Tipus == "l") && t.Tag.Identitas != "")
                .OrderBy(t => t.Ev);

            Console.WriteLine("3. feladat:");

            foreach (var item in query)
            {
                Console.WriteLine($"Név: {item.Tag.Nev}, Identitás: {item.Tag.Identitas}, Tagság: {item.Tipus}, Év: {item.Ev}");
            }
        }

        public void F4mikor()
        {
            var query = lista
                .GroupBy(t => t.Tag.Id)
                .Select(g => new
                {
                    Nev = g.First().Tag.Nev,
                    Ev = g.Min(t => t.Ev)
                })
                .OrderBy(t => t.Nev);

            Console.WriteLine("4. feladat:");

            foreach (var item in query)
            {
                Console.WriteLine($"Név: {item.Nev}, Első tagság éve: {item.Ev}");
            }
        }

        public void F5arany()
        {
            var tagok = lista
                .GroupBy(t => t.Tag.Id)
                .Select(g => g.First().Tag);

            double arany = (double)tagok.Count(t => t.Nem == "n") / tagok.Count();

            Console.WriteLine("5. feladat:");
            Console.WriteLine($"A nők aránya: {arany}");
        }

        public void F6atlag()
        {
            var query = lista
                .GroupBy(t => t.Tag.Id)
                .Where(g => g.Any(t => t.Tipus == "l") && g.Any(t => t.Tipus == "r"))
                .Select(g => new
                {
                    LevelezoiEv = g.Where(t => t.Tipus == "l").Min(t => t.Ev),
                    RendesEv = g.Where(t => t.Tipus == "r").Min(t => t.Ev)
                })
                .Where(t => t.RendesEv > t.LevelezoiEv)
                .Average(t => t.RendesEv - t.LevelezoiEv);

            Console.WriteLine("6. feladat:");
            Console.WriteLine($"Átlagosan {query} évig voltak levelező tagok.");
        }

        public void F7Teller()
        {
            var teller = lista
                .Where(t => t.Tag.Nev == "Teller Ede" && t.Tipus == "t")
                .First();

            var query = lista
                .Where(t => t.Tipus == "t")
                .Where(t => t.Ev <= teller.Ev)
                .Where(t => t.Tag.Elhunyt == null || t.Tag.Elhunyt >= teller.Tag.Elhunyt)
                .OrderBy(t => t.Tag.Nev);

            Console.WriteLine("7. feladat:");

            foreach (var item in query)
            {
                Console.WriteLine($"Név: {item.Tag.Nev}, Év: {item.Ev}, Elhunyt: {item.Tag.Elhunyt}");
            }
        }

        public void F8rendes()
        {
            var query = lista
                .Where(t => t.Tipus == "r" && t.Ev >= 1901 && t.Ev <= 2000)
                .GroupBy(t => t.Ev)
                .OrderBy(g => g.Key);

            Console.WriteLine("8. feladat:");

            foreach (var csoport in query)
            {
                Console.WriteLine($"Év: {csoport.Key}");

                foreach (var item in csoport.OrderBy(t => t.Tag.Nev))
                {
                    Console.WriteLine($"Név: {item.Tag.Nev}");
                }
            }
        }
    }
}