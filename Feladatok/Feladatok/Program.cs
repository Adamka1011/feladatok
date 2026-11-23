using Collections;

namespace Feladatok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 1. Filmek hosszát tároló lista
             * - hozz létre egy filmek hosszát (percben) tároló listát az alábbi film hosszakkal:
             *      89, 125, 215, 102, 378, 101, 101, 86, 97, 187
             * - írd ki konzolra az összes filmhosszat a listából
             */

            //2. írd ki, hogy hány 'film' van a listában

            //3. írd ki, hogy van-e 101 hosszú film a listában

            //4. töröld ki a 101 hosszú filmet a listából és ezután írd ki újra a lista tartalmát és hogy jelenleg hány film van a listában

            //5. illeszd be a 2. helyre a '123' számot

            //6. keresd meg a '123' hosszú film indexét a listában és irasd ki a konzolra

            //7. amit a 6-os feladatban kaptál indexet: töröld ki a számot ezen az indexen

            //8. irasd ki a listában lévő elemeket

            //9. fordítsd meg a listában lévő elemek sorrendjét és írasd ki a konzolra újra a lista elemeit

            //10. rendezd növekvő sorrendbe a lsta elemeit, és írd ki őkat a konzolra

            Director jackson = new Director() { Name = "Jackson" };
            Director kurosawa = new Director() { Name = "Kurosawa" };
            Director scott = new Director() { Name = "Scott" };

            Movie abc = new Movie() { Title = "abc", Length = 123, Directo = jackson };
            Movie abcd = new Movie() { Title = "abcd", Length = 230, Directo = jackson };
            Movie samurai = new Movie() { Title = "samurai", Length = 89, Directo = kurosawa };
            Movie alien = new Movie() { Title = "alien", Length = 117, Directo = scott };
            Movie runner = new Movie() { Title = "runner", Length = 117, Directo = scott };

            List<Movie> Movies = new List<Movie>();
            Movies.Add(abc);
            Movies.Add(abcd);
            Movies.Add(samurai);
            Movies.Add(alien);
            Movies.Add(runner);

            foreach (var movie in Movies)
            {
                Console.WriteLine(movie.Title);
            }
            Console.WriteLine($"\nFilmek száma a listában: {Movies.Count}");

            Console.WriteLine(Movies.Contains(samurai));
            Movies.Remove(samurai);

            Console.WriteLine();
            foreach (var movie in Movies)
            {
                Console.WriteLine(movie.Title);
            }

            Movie matyi = new Movie() { Title = "matyi", Length = 69, Directo = jackson };
            Movies.Insert(Movies.Count - 1, matyi);

            Console.WriteLine();
            foreach (var movie in Movies)
            {
                Console.WriteLine(movie.Title);
            }

            Console.WriteLine();
            foreach (var movie in Movies)
            {
                Console.WriteLine($"{movie.Title}, hossz: {movie.Length}");
            }

            int legrovidebb = 1000;
            foreach (var movie in Movies)
            {
                if(movie.Length < legrovidebb)
                {
                    legrovidebb = movie.Length;
                }                
            }
            string rovid = "";
            foreach (var movie in Movies)
            {
                
                if (movie.Length == legrovidebb)
                {
                    rovid = movie.Title;
                }
            }
            Console.WriteLine(rovid);

            int leghosszabb = 0;
            foreach (var movie in Movies)
            {
                if (movie.Length > leghosszabb)
                {
                    leghosszabb = movie.Length;
                }
            }
            string hosszu = "";
            foreach (var movie in Movies)
            {
                if (movie.Length == leghosszabb)
                {
                    hosszu = movie.Title;
                }
            }
            Console.WriteLine(hosszu);

            Movie masodik = Movies[1];

            Console.WriteLine($"cím: {masodik.Title}, rendező: {masodik.Directo}");

            double atlag = 0;
            foreach (var movie in Movies)
            {
                atlag += movie.Length;
            }
            Console.WriteLine($"átlag filmhossz: { atlag / Movies.Count}");

            int leghosszabbcim = 0;
            foreach (var movie in Movies)
            {
                if (movie.Title.Length > leghosszabbcim)
                {
                    leghosszabbcim = movie.Title.Length;
                }
            }
            string hosszucim = "";
            foreach (var movie in Movies)
            {
                if (movie.Title.Length == leghosszabbcim)
                {
                    hosszucim = movie.Title;
                }
            }
            Console.WriteLine($"Leghosszabb cím: {hosszucim}");

            Console.WriteLine();
            foreach (var movie in Movies)
            {
                Console.WriteLine($"cím: {movie.Title}, hossz: {movie.Length} perc, rendező: {movie.Directo}");
            }
        }
    }
}
