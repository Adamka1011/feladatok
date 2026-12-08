using System;

namespace Collections_gyakorlas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Gyumolcs alma = new Gyumolcs("alma", 0.4, "piros", 120);
            Gyumolcs korte = new Gyumolcs("korte", 0.3, "zöld", 120);
            Gyumolcs narancs = new Gyumolcs("narancs", 1.4, "narancssárga", 89);
            Gyumolcs banan = new Gyumolcs("banan", 0.8, "zöld", 45);
            Gyumolcs szilva = new Gyumolcs("szilva", 0.2, "piros", 100);

            List<Gyumolcs> gyumolcsok = new List<Gyumolcs>() { alma, korte, narancs, banan, szilva};

            #region Elso feladat - legnagyobb/legkisebb
            /*
                Írd ki minden gyümölcs nevét a gyumolcsok listából
                Keresd meg a legnehezebb gyümölcsöt és írd ki a nevét és súlyát
             */
            Console.WriteLine("\nElső feladat");

            foreach(Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine(gyumolcs.Nev);
            }

            Gyumolcs legnehezebbGyumolcs = gyumolcsok[0];

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if(gy.Suly > legnehezebbGyumolcs.Suly)
                {
                    legnehezebbGyumolcs = gy;
                }
            }

            Console.WriteLine($"Legnehezebb gyümölcs: {legnehezebbGyumolcs.Nev}, {legnehezebbGyumolcs.Suly}");



            /*
                Írd ki minden gyümölcs súlyát a gyumolcsok listából
                Keresd meg a legkonnyebb gyumolcsot és írd ki a nevét és súlyát
             */
            Console.WriteLine();
            foreach(Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine($"Súly: {gyumolcs.Suly} kg?");
            }

            Gyumolcs legkonnyebbGyumolcs = gyumolcsok[0];
            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                if(gyumolcs.Suly < legkonnyebbGyumolcs.Suly)
                {
                    legkonnyebbGyumolcs = gyumolcs;
                }
            }
            Console.WriteLine($"Legkönyebb gyümölcs: {legkonnyebbGyumolcs.Nev}, súly: {legkonnyebbGyumolcs.Suly} kg?");
            /*
                Írd ki minden gyümölcs nevét és árát a gyumolcsok listából 
                Keresd meg a legolcsóbb gyumolcsot és írd ki a nevét és az árát
             */
            Console.WriteLine();
            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine($"Gyümölcs: {gyumolcs.Nev}, Ár: {gyumolcs.Ar}");
            }

            Gyumolcs legolcsobbGyumolcs = gyumolcsok[0];
            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                if (gyumolcs.Ar < legolcsobbGyumolcs.Ar)
                {
                    legolcsobbGyumolcs = gyumolcs;
                }
            }
            Console.WriteLine($"Legolcsóbb gyümölcs: {legolcsobbGyumolcs.Nev}, ár: {legolcsobbGyumolcs.Ar} Ft");
            /*
                Írd ki minden gyümölcs nevét és árát a gyumolcsok listából
                Keresd meg a legdrágább gyumolcsot és írd ki a nevét és az árát
                Ha több gyümölcs is van, ami legdrágább, akkor írd ki mindegyik nevét + árát
             */
            Console.WriteLine();
            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine($"Gyümölcs: {gyumolcs.Nev}, Ár: {gyumolcs.Ar}");
            }

            int legdragabbGyumolcs = gyumolcsok.Max(x => x.Ar);

            List<Gyumolcs> legdragabbGyumolcsok = new List<Gyumolcs>();

            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                if (gyumolcs.Ar == legdragabbGyumolcs)
                {
                    legdragabbGyumolcsok.Add(gyumolcs);
                }
            }

            Console.WriteLine("\nLegdrágább gyümölcsök");
            foreach (Gyumolcs gyumolcs in legdragabbGyumolcsok)
            {
                Console.WriteLine($"Gyümölcs: {gyumolcs.Nev}, Ár: {gyumolcs.Ar}");
            }

            /*
                Írd ki minden gyümölcs nevét és súlyát a gyumolcsok listából
                Keresd meg a KÉT legkönyebb gyümölcsöt és írd ki a nveüket és súlyukat
             */


            #endregion

            #region Masodik feladat - átlag számítás

            /*
             * Írd ki a gyümölcsök átlag súlyát
             */
            Console.WriteLine();
            int gyumolcsokSzama = gyumolcsok.Count;
            double osszSuly = 0;
            foreach (Gyumolcs gy in gyumolcsok)
            {
                osszSuly += gy.Suly;
            }
            double atlagSuly = osszSuly / gyumolcsokSzama;
            Console.WriteLine($"A gyumolcsok átlag súlya: {atlagSuly}");
            Console.WriteLine($"A gyumolcsok átlag súlya: {Math.Round(atlagSuly, 2)}");
            /*
             * Írd ki a gyümölcsök átlag árát
             */
            Console.WriteLine();
            double osszAr = 0;
            foreach (Gyumolcs gy in gyumolcsok)
            {
                osszAr += gy.Ar;
            }
            double atlagAr = osszAr / gyumolcsokSzama;
            Console.WriteLine($"A gyumolcsok átlag ára: {Math.Round(atlagAr, 2)} Ft");
            /*
             * Írd ki a piros gyümölcsök átlag árát
             */
            Console.WriteLine();
            int pirosok = 0;
            double osszPirosAr = 0;
            foreach (Gyumolcs gy in gyumolcsok)
            {
                if(gy.Szin == "piros")
                {
                    osszPirosAr += gy.Ar;
                    pirosok++;
                } 
            }
            double atlagPirosAr = osszPirosAr / pirosok;
            Console.WriteLine($"A piros gyumolcsok átlag ára: {Math.Round(atlagPirosAr, 2)} Ft");
            /*
             * Írd ki azon gyümölcsök átlag súlyát, amik 1.0 súly alatt vannak
             */
            Console.WriteLine();
            int konnyuek = 0;
            double osszKonnyuSuly = 0;
            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Suly < 1.0)
                {
                    osszKonnyuSuly += gy.Suly;
                    konnyuek++;
                }
            }
            double atlagKonnyuSuly = osszKonnyuSuly / konnyuek;
            Console.WriteLine($"A 1.0-nál kevesebb súlyú gyumolcsok átlag súlya: {Math.Round(atlagKonnyuSuly, 2)}");
            #endregion

            #region Harmadik feladat - beépített metódusok
            Console.WriteLine("\nHarmadik feladat========================");
            /*
            * Hozz létre egy új gyümölcsöt
            * Nézd meg, hogy benne van-e a gyümölcs listában - még nem szabad benne lennie
            * Helyezd be a listában az utolsó előtti helyre
            * Írd ki, mi van a 4-es indexű helyen a listában (neve)
            */
            Console.WriteLine();
            Gyumolcs kiwi = new Gyumolcs("kiwi", 0.3, "zöld", 56);
            bool kiwiBenneVane = gyumolcsok.Contains(kiwi);
            Console.WriteLine($"Benne van-e a kiwi: {kiwiBenneVane}");

            gyumolcsok.Insert(gyumolcsok.Count - 2, kiwi);
            Console.WriteLine($"Negyedik index gyümölcs neve: {gyumolcsok[4].Nev}");

            /*
            * Hozz létre egy új gyümölcsöt
            * Nézd meg, hogy benne van-e a gyümölcs listában - még nem szabad benne lennie
            * Helyezd be a listában az utolsó helyre
            * Írd ki, mi van a 0 indexű helyen a listában
            */
            Console.WriteLine();
            Gyumolcs dinnye = new Gyumolcs("dinnye", 4.0, "zöld", 250);
            bool dinnyeBenneVane = gyumolcsok.Contains(dinnye);
            Console.WriteLine($"Benne van-e a dinnye: {dinnyeBenneVane}");

            gyumolcsok.Insert(gyumolcsok.Count - 1, dinnye);
            Console.WriteLine($"Nulladik index gyümölcs neve: {gyumolcsok[0].Nev}");
            /*
            * Helyezd be az utolsó helyre a banánt (hogy 2 banán legyena listában)
            * Írd ki, hogy mi a banán indexe
            */
            Console.WriteLine();
            gyumolcsok.Insert(gyumolcsok.Count - 1, banan);
            Console.WriteLine($"Banán indexe: {gyumolcsok.IndexOf(banan)}");
            /* 
            * Írd ki a listában lévő gyümölcsök nevét
            * Töröld ki a banánt a listából
            * Írd ki a listában lévő gyümölcsök nevét
            */
            Console.WriteLine("\nGyümölcsök:");
            foreach(Gyumolcs gy in gyumolcsok)
            {
                Console.WriteLine(gy.Nev);
            }
            gyumolcsok.Remove(banan);
            Console.WriteLine("\nBanán remove:");
            foreach (Gyumolcs gy in gyumolcsok)
            {
                Console.WriteLine(gy.Nev);
            }
            /* 
            * Add hozzá a banánt a listához
            * Írd ki a listában lévő gyümölcsök nevét
            * Töröld ki az utolsó indexen lévő gyümölcsöt a listából
            * Írd ki a listában lévő gyümölcsök nevét
            */
            Console.WriteLine("\nPlusz egy banán: ");
            gyumolcsok.Add(banan);
            foreach (Gyumolcs gy in gyumolcsok)
            {
                Console.WriteLine(gy.Nev);
            }
            gyumolcsok.RemoveAt(gyumolcsok.Count - 1);
            Console.WriteLine("\nUtolsó indexen lévőt kivesszük: ");
            foreach (Gyumolcs gy in gyumolcsok)
            {
                Console.WriteLine(gy.Nev);
            }
            /*
            * Hozz létre 2 új gyümölcsöt, hozz létre egy új listát és helyezd bele a 2  gyümölcsöt.
            * Nézd meg mindkét listában, hogy benne van-e az 'alma' - az újban benne kell lennie, a régiben nem
            * Helyezd az új listát a régi végére
            * Írd ki, mi van a az utolsó és utolsó előtti indexű helyen a régi listában
            * 
            * Helyezd az új listát a régi listába megint, de most úgy, hogy a 2-es indexről kezdődve illeszd be
            */
            Console.WriteLine("\nKét új gyümölcs");
            Gyumolcs szolo = new Gyumolcs("szőlő", 0.5, "lila", 55);
            Gyumolcs ananasz = new Gyumolcs("ananász", 3.0, "sárga", 150);

            List<Gyumolcs> gyumolcsok2 = new List<Gyumolcs>();
            gyumolcsok2.Add(szolo);
            gyumolcsok2.Add(ananasz);

            Console.WriteLine(gyumolcsok.Contains(alma));
            Console.WriteLine(gyumolcsok2.Contains(alma));

            gyumolcsok.AddRange(gyumolcsok2);

            Console.WriteLine($"Utolsó: {gyumolcsok[gyumolcsok.Count - 1].Nev}");
            Console.WriteLine($"Utolsó előtti: {gyumolcsok[gyumolcsok.Count - 2].Nev}");

            gyumolcsok.InsertRange(2, gyumolcsok2);
            Console.WriteLine("\nInsertRange: ");
            foreach (Gyumolcs gy in gyumolcsok)
            {
                Console.WriteLine(gy.Nev);
            }
            #endregion

            #region Negyedik feladat - dictionary kiírás

            Dictionary<string, Gyumolcs> kedvencGyumolcs = new Dictionary<string, Gyumolcs>()
            {
                ["béla"] = alma,
                ["jános"] = korte,
                ["géza"] = narancs,
                ["ildi"] = alma
            };

            /*
                Írd ki a kedvenc gyümölcs szótárban lévő összes ember nevét és a kedvenc gyümölcsük nevét
                Írd ki, hogy 'jános'-nak mi a kedvenc gyümölcse (a nevét)
                Változtasd meg 'jános' kedvenc gyümölcsét szilva-ra
            */
            foreach(KeyValuePair<string, Gyumolcs> keyValuePair in kedvencGyumolcs)
            {
                string nev = keyValuePair.Key;
                Gyumolcs kedvencGy = keyValuePair.Value;

                Console.WriteLine($"{nev} kedvenc gyümölcse: {kedvencGy.Nev}");
            }
            Console.WriteLine();
            Gyumolcs janosGyumolcse = kedvencGyumolcs["jános"];
            Console.WriteLine($"János kedvenc gyümölcse: {janosGyumolcse.Nev}");

            kedvencGyumolcs["jános"] = szilva;
            Gyumolcs janosGyumolcse2 = kedvencGyumolcs["jános"];
            Console.WriteLine($"János kedvenc gyümölcse: {janosGyumolcse2.Nev}");
            /*
                Írd ki azoknak az embereknek a nevét, kedvenc gyümölcsének nevét és súlyát, akiknek a kedvenc gyümölcse 0.5 súly fölött van
                Írd ki, hogy mi 'géza a kedvenc gyümölcse (neve és súlya)
                Vedd fel 'ödön'-t a dictionary-be és legyen a kedvencs gyümölcse az alma
            */
            Console.WriteLine("\n0.5 súly felett:");
            foreach (KeyValuePair<string, Gyumolcs> keyValuePair in kedvencGyumolcs)
            {
                string nev = keyValuePair.Key;
                Gyumolcs kedvencGy = keyValuePair.Value;
                if (kedvencGy.Suly > 0.5)
                {
                    Console.WriteLine($"{nev} kedvenc gyümölcse: {kedvencGy.Nev}, súly: {kedvencGy.Suly}");
                }
            }

            Console.WriteLine();
            Gyumolcs gezaKedvence = kedvencGyumolcs["géza"];
            Console.WriteLine($"Géza kedvenc gyümölcse: {gezaKedvence.Nev}, súly: {gezaKedvence.Suly}");

            kedvencGyumolcs["ödön"] = alma;


            /*
            * Írd ki azon emberek nevét , kedvenc gyümölcsének nevét, színét és árát
            * akik kedvenc gyümölcse 'piros' ÉS az ára 90 fölött van
            */
            Console.WriteLine("\npiros és ár 90 felett:");
            foreach (KeyValuePair<string, Gyumolcs> keyValuePair in kedvencGyumolcs)
            {
                string nev = keyValuePair.Key;
                Gyumolcs kedvencGy = keyValuePair.Value;
                if (kedvencGy.Ar > 90 && kedvencGy.Szin == "piros")
                {
                    Console.WriteLine($"{nev} kedvenc gyümölcse: {kedvencGy.Nev}, ár: {kedvencGy.Ar}, szín: {kedvencGy.Szin}");
                }
            }

            /* !!!!! Az egészet egy for/foreach ciklussal oldd meg:
            * 
            * Azok az emberek, akiknek a kedvenc gyümölcse 'piros':
            *  - írd ki az ember nevét és a gyümölcs nevét és színét és súlyát
            * Azok az emberek, akinek a kedvenc gyümölcse 'zöld'
            *  - ha a gyümölcs súlya 0.5 alatt van: 
            *      -  írd ki az ember nevét és a gyümölcs nevét és színét és súlyát
            *  - ha a gyümölcs súlya 0.5 felett van: 
            *      -  írd ki az ember nevét és a gyümölcs nevét és színét és árát
            */
            Console.WriteLine("\nSok ágas foreach:");
            foreach (KeyValuePair<string, Gyumolcs> keyValuePair in kedvencGyumolcs)
            {
                string nev = keyValuePair.Key;
                Gyumolcs kedvencGy = keyValuePair.Value;
                if (kedvencGy.Szin == "piros")
                {
                    Console.WriteLine($"{nev} kedvenc gyümölcse: {kedvencGy.Nev}, súly: {kedvencGy.Suly}, szín: {kedvencGy.Szin}");
                }
                else if (kedvencGy.Szin == "zöld")
                {
                    if(kedvencGy.Suly < 0.5)
                    {
                        Console.WriteLine($"{nev} kedvenc gyümölcse: {kedvencGy.Nev}, súly: {kedvencGy.Suly}, szín: {kedvencGy.Szin}");
                    }
                    else if (kedvencGy.Suly > 0.5)
                    {
                        Console.WriteLine($"{nev} kedvenc gyümölcse: {kedvencGy.Nev}, ár: {kedvencGy.Ar}, szín: {kedvencGy.Szin}");
                    }
                    else
                    {
                        Console.WriteLine("Ez fix egy zöld gyümölcs ami 0.5 kg");
                    }
                }
                else
                {
                    Console.WriteLine($"{nev} gyümölcse nincs egyik kategóriában sem");
                }
            }

            #endregion

            #region Otodik feladat - dictionary számolás

            /*
             * Írd ki, hogy a dictionary-ben lévő gyümölcsök-nek mi az átlagos súlya
             */

            /*
             * Írd ki, hogy a dictionary-ben lévő gyümölcsök-nek mi az átlagos ára
             */

            /*
                Írd ki a 'zöld' gyümölcsök átlagos árát és súlyát
             */

            /*
                Írd ki, hogy a dictionary-ben lévő gyümölcsök közül melyik a 2 legnehezebb
             */


            #endregion

            #region Hatodik feladat - dictionary beépitett metódus
            #endregion

            #region Hetedik feladat - dictionary listával
            #endregion
        }
    }
}
