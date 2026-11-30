namespace Collections_array_dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] dailyVisitors = [120, 180, 150, 240, 300];

            Dinosaur Rex = new Dinosaur("Rex", 12, 8000, true);
            Dinosaur Blue = new Dinosaur("Blue", 5, 150, true);
            Dinosaur Leafy = new Dinosaur("Leafy", 20, 6000, false);
            Dinosaur Spike = new Dinosaur("Spike", 15, 4000, false);
            Dinosaur Tiny = new Dinosaur("Tiny", 2, 3, true);
            Dinosaur Thunder = new Dinosaur("Thunder", 30, 25000, false);

            Dinosaur[] dinosaurs = [Rex, Blue, Leafy, Spike, Tiny, Thunder];

            int avgVisitors = (int)dailyVisitors.Average();
            Console.WriteLine($"Átlagos látogatószám: {avgVisitors}");

            foreach(var day in dailyVisitors)
            {
                if(day > avgVisitors)
                {
                    Console.WriteLine($"Átlag feletti látogatók=> nap: {Array.IndexOf(dailyVisitors, day) + 1}, látogatók száma: {day}");
                }
            }

            double carnivoresWeight = 0;

            int carnivores = 0;
            double herbivoresWeight = 0;
            int herbivores = 0;
            foreach (var d in dinosaurs)
            {
                if(d.IsCarnivore == true)
                {
                    carnivoresWeight += d.Weight;
                    carnivores++;
                }
                else
                {
                    herbivoresWeight += d.Weight;
                    herbivores++;
                }
            }
            Console.WriteLine($"Húsevők átlag tömege: {Math.Round(carnivoresWeight / carnivores, 2)}");

            Console.WriteLine($"Növényevők átlag tömege: {Math.Round(herbivoresWeight / herbivores, 2)}");
            
            int youngestHerbivore = dinosaurs[0].Age;
            foreach (var d in dinosaurs)
            {
                if (d.IsCarnivore == false)
                {
                    if (d.Age < youngestHerbivore)
                    {
                        youngestHerbivore = d.Age;
                    }
                }
            }
            foreach (var d in dinosaurs)
            {
                if (d.Age == youngestHerbivore)
                {
                    Console.WriteLine("\nLegfiatalabb növényevő");
                    d.PrintInfo();
                }
            }


            double[] weightInTons = new double[dinosaurs.Length];
            for (int i = 0; i < dinosaurs.Length; i++)
            {
                weightInTons[i] = dinosaurs[i].Weight / 1000;
                Console.WriteLine($"Név: {dinosaurs[i].Name} tömeg: {weightInTons[i]} tonna");
            }

            Array.Reverse(dinosaurs);
            Console.WriteLine("\n10 évnél idősebb és 5000 kg-nál nehezebb dínók:");
            foreach (var d in dinosaurs)
            {
                if (d.Age > 10 && d.Weight > 5000)
                {
                    d.PrintInfo();
                }
            }

            Dinosaur Rocky = new Dinosaur("Rocky", 18, 5000, false);
            Dinosaur Claw = new Dinosaur("Claw", 10, 2000, true);
            Dinosaur Pip = new Dinosaur("Pip", 1, 2, true);


            List<Dinosaur> dinosaurList = new List<Dinosaur>() {Rocky, Claw, Pip };

            Dinosaur Flash = new Dinosaur("Flash", 4, 200, false);
            Dinosaur Amber = new Dinosaur("Amber", 7, 900, false);
            dinosaurList.Add(Flash);
            dinosaurList.Add(Amber);


            Console.WriteLine("\nFiatal dínók:");
            List<Dinosaur> dinok = new List<Dinosaur>();
            foreach (var d in dinosaurList)
            {
                if(d.Age < 5) 
                {
                    Console.WriteLine(d.Name);
                    dinok.Add(d);
                }
            }
            foreach (var d in dinok)
            {
                dinosaurList.Remove(d);
            }


            Console.WriteLine("\nDínólista");
            foreach (var d in dinosaurList)
            {
                d.PrintInfo();
            }

            List<Dinosaur> carnivore = new List<Dinosaur>();

            foreach (var d in dinosaurList)
            {
                if (d.IsCarnivore)
                {
                    carnivore.Add(d);
                }
            }
            double ossztomeg = 0;
            foreach (var d in carnivore)
            {
                ossztomeg += d.Weight;
            }
            Console.WriteLine($"Dínólista össztömege: {ossztomeg}");
        }
    }
}
