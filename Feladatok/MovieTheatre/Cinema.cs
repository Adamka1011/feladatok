using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTheatre
{
    internal class Cinema
    {
        private int nrOfRooms;

        public string Name { get; private set; }
        public int NrOfRooms { get => nrOfRooms; 
            set {
                if(value >= 0)
                {
                    nrOfRooms = value;
                }        
            }  
        }
        internal List<Movie> Movies { get; set; }

        public Dictionary<int, List<Movie>> Screenings { get; set; }

        public Cinema(string name, int nrOfRooms)
        {
            this.Name = name;
            this.nrOfRooms = nrOfRooms;
            this.Movies = new List<Movie>();
            Screenings = new Dictionary<int, List<Movie>>();
        }
        public Cinema(string name, int nrOfRooms, List<Movie> movies)
        {
            this.Name = name;
            this.nrOfRooms = nrOfRooms;
            this.Movies = movies;
            Screenings = new Dictionary<int, List<Movie>>();
        }


        public bool AddMovie(Movie movie)
        {
            if (Movies.Contains(movie))
            {
                return false;
            }
            else
            {
                Movies.Add(movie);
                return true;
            }
        }
        public int AverageInYear(int year)
        {
            int sum = 0;
            int sum2 = 0;
            foreach (var movie in Movies)
            {
                if (movie.PubYear == year)
                {
                    sum += 1;
                    sum2 += movie.Length;
                }
            }
            return sum2 / sum;
        }
        public void InitEmptyCinema()
        {
            for (int i = 0; i < NrOfRooms; i++)
            {
                Screenings[i] = new List<Movie>();
            } 
        }
        public void ExistingRoom(int roomId)
        {
            if (Screenings.ContainsKey(roomId) == true)
            {
                foreach (KeyValuePair<int, List<Movie>> kvp in Screenings)
                {
                    List<Movie> list = kvp.Value;
                    foreach (Movie movie in list)
                    {
                        if (kvp.Key == roomId)
                        {
                            Console.WriteLine($"{roomId}-s teremben vetített filmek: {movie.Title}");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Nincs ilyen terem");
            }
        }
    }
}
