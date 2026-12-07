namespace MovieTheatre
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Movie action1 = new Movie("Action1", 110, 2026);
            Movie action2 = new Movie("Action2", 139, 2026);
            Movie comedy1 = new Movie("Comedy1", 123, 2025);
            Movie comedy2 = new Movie("Comedy2", 98, 1994);
            Movie historicall = new Movie("Historicall 1", 76, 2000);

            Cinema puskas = new Cinema("Puskas", 4);

            puskas.AddMovie(action1);
            puskas.AddMovie(action2);
            puskas.AddMovie(comedy1);
            puskas.AddMovie(comedy2);
            bool asd = puskas.AddMovie(historicall);
            bool asd2 = puskas.AddMovie(historicall);
            Console.WriteLine(asd);
            Console.WriteLine(asd2);

            Movie masodik = puskas.Movies[2];
            Console.WriteLine(masodik.Title);
            Movie backToTheFuture = new Movie("Back to the future", 116, 1985);

            puskas.Movies.Insert(2, backToTheFuture);

            Movie second = puskas.Movies[2];
            Console.WriteLine(second.Title);
            Console.WriteLine(puskas.Movies.IndexOf(masodik));

            Movie last = puskas.Movies[puskas.Movies.Count - 1];
            last.Length = 100;
            Console.WriteLine($"Cím: {last.Title}, Hossz: {last.Length}");

            int shortest = puskas.Movies.Min(x => x.Length);
            foreach(var movie in puskas.Movies)
            {
                if(movie.Length == shortest)
                {
                    Console.WriteLine(movie.Title);
                }
            }
            int sum = 0;
            int sum2 = 0;
            foreach(var movie in puskas.Movies)
            {
                if(movie.PubYear == 2026)
                {
                    sum+= 1;
                    sum2 += movie.Length;
                }
            }
            Console.WriteLine(sum2 / sum);

            puskas.InitEmptyCinema();

            puskas.Screenings[1].Add(action1);
            puskas.Screenings[1].Add(action2);
            puskas.Screenings[2].Add(comedy1);
            puskas.Screenings[2].Add(comedy2);
            puskas.Screenings[3].Add(historicall);

            int dictionarycount = puskas.Screenings.Count;
            Console.WriteLine(dictionarycount);
            
            foreach(KeyValuePair<int, List<Movie>> kvp in puskas.Screenings)
            {
                int room = kvp.Key;
                Console.WriteLine($"Kulcs - terem: {room}");

                List<Movie> list = kvp.Value;
                foreach(Movie movie in list)
                {
                    Console.WriteLine($"Érték - filmek: {movie.Title}");
                }
            }

            Console.WriteLine($"Van 2-es kulcs a dictionaryben?: {puskas.Screenings.ContainsKey(2)}");
            if(puskas.Screenings.ContainsKey(2) == true)
            {
                foreach (KeyValuePair<int, List<Movie>> kvp in puskas.Screenings)
                {
                    List<Movie> list = kvp.Value;
                    foreach (Movie movie in list)
                    {
                        if (kvp.Key == 2)
                        {
                            Console.WriteLine($"2-es teremben vetített filmek: {movie.Title}");
                        }
                    }
                }
            }
            puskas.ExistingRoom(1);
            Console.WriteLine("\nVan-e 6-os terem?");
            puskas.ExistingRoom(6);

            int longest = puskas.Movies.Max(x => x.Length);
            foreach (KeyValuePair<int, List<Movie>> kvp in puskas.Screenings)
            {
                List<Movie> list = kvp.Value;
                foreach (Movie movie in list)
                {
                    if (longest == movie.Length)
                    {
                        Console.WriteLine($"2-es teremben vetített filmek: {movie.Title}");
                    }
                }
            }
        }
    }
}
