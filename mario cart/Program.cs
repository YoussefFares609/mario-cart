
class Program
{
    static void Main()
    {
        // Startar spelet
        new RaceGame().Run();
    }
}

class RaceGame
{
    Random rand = new Random(); // Slumpgenerator
    double money = 100.0; // Pengar
    List<Car> cars;// Lista med bilar

    public RaceGame()
    {
        // Skapar bilar
        cars = new List<Car>
        {
            new Car("Mario", 3, 120, 85),
            new Car("Luigi", 4, 115, 80),
            new Car("Peach", 2, 130, 78),
            new Car("Yoshi", 4, 125, 70),
            new Car("Bowser", 3, 140, 60),
            new Car("Toad", 5, 100, 90),
            new Car("Daisy", 3, 135, 75),
            new Car("Wario", 2, 150, 55)
        };
    }

    public void Run()
    {
        bool playing = true;
        while (playing)
        {
            Console.Clear();
            Console.WriteLine("=== Mario Kart Text Race ===");
            Console.WriteLine($"Balance: ${money:0.00}\n");

            Console.WriteLine("Racers:\n");
            // Skriver ut alla bilar
            for (int i = 0; i < cars.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {cars[i].Name.PadRight(8)}  Acc:{cars[i].Acceleration,2}  Top:{cars[i].TopSpeed,3}  Rel:{cars[i].Reliability,3}");
            }
            // Väljer bil
            Console.Write("\nPick a car to bet on (1-" + cars.Count + "): ");
            if (!int.TryParse(Console.ReadLine(), out int pick) || pick < 1 || pick > cars.Count)
            {
                Console.WriteLine("Invalid selection. Press any key to continue.");
                Console.ReadKey();
                continue;
            }
            // Sätter insats
            Console.Write($"How much do you bet? (You have ${money:0.00}): $");
            if (!double.TryParse(Console.ReadLine(), out double bet) || bet <= 0 || bet > money)
            {
                Console.WriteLine("Invalid bet amount. Press any key to continue.");
                Console.ReadKey();
                continue;
            }

            money -= bet;
            Console.WriteLine($"\n${bet:0.00} wagered on {cars[pick - 1].Name}. Race starting...");
            Thread.Sleep(900);

            var racers = cars.Select(c => c.Clone()).ToList();

            var winner = RunRaceSimulation(racers);
            // Visar vinnaren
            Console.WriteLine($"\n>>> Winner: {winner.Name} <<<");
            if (winner.Name == racers[pick - 1].Name)
            {
                double payout = bet * 3.0;
                money += payout;
                Console.WriteLine($"You won! Payout: ${payout:0.00}. New balance: ${money:0.00}");
            }
            else
            {
                Console.WriteLine($"You lost ${bet:0.00}. New balance: ${money:0.00}");
            }
            // Kollar om pengarna är slut
            if (money <= 0) 
            {
                Console.WriteLine("You're out of money. Game over.");
                break;
            }
            // Spela igen?
            Console.Write("\nPlay again? (y/n): ");
            string again = Console.ReadLine().Trim().ToLower();
            if (again != "y") playing = false;
        }

        Console.WriteLine("Thanks for playing! Press any key to exit.");
        Console.ReadKey();
    }

    private Car RunRaceSimulation(List<Car> racers)
    {
        const int finishDistance = 100;
        bool finished = false;
        Car winner = null;
        // Startvärden
        foreach (var r in racers) { r.Progress = 0; r.DisabledFor = 0; }

        while (!finished)
        {
            Console.Clear();
            Console.WriteLine("=== Race In Progress ===\n");
            // Flyttar bilarna framåt
            foreach (var r in racers)
            {
                if (r.DisabledFor > 0)
                {
                    r.DisabledFor--;
                }
                else
                {
                    r.StepMove(rand);
                }

                int bars = Math.Min(20, r.Progress / 5);
                string bar = new string('■', bars).PadRight(20, ' ');
                string status = r.DisabledFor > 0 ? " (STALLED)" : "";
                Console.WriteLine($"{r.Name.PadRight(8)}: {bar} {r.Progress,3}%{status}");
            }
            // Slumpmässiga händelser
            if (rand.NextDouble() < 0.08)
            {
                var unlucky = racers[rand.Next(racers.Count)];
                if (rand.NextDouble() < 0.5)
                {
                    unlucky.Progress = Math.Max(0, unlucky.Progress - rand.Next(3, 12));
                    unlucky.DisabledFor = rand.Next(1, 4);
                    Console.WriteLine($"\nEvent: {unlucky.Name} spins and stalls!");
                }
                else
                {
                    unlucky.Progress = Math.Min(finishDistance, unlucky.Progress + rand.Next(5, 14));
                    Console.WriteLine($"\nEvent: {unlucky.Name} gets a boost!");
                }
            }
            // Avgör vinnaren
            var leaders = racers.Where(r => r.Progress >= finishDistance).ToList();
            if (leaders.Count > 0)
            {
                winner = racers.OrderByDescending(r => r.Progress + rand.NextDouble()).First();
                finished = true;
            }

            Thread.Sleep(300);
        }

        Console.WriteLine("\nFinalizing...");
        Thread.Sleep(600);

        return winner;
    }
}

class Car
{
    public string Name { get; private set; }
    public int Acceleration { get; private set; }
    public int TopSpeed { get; private set; }
    public int Reliability { get; private set; }
    public int Progress { get; set; }
    public int DisabledFor { get; set; }

    public Car(string name, int accel, int topSpeed, int reliability)
    {
        // Sätter bilens egenskaper
        Name = name;
        Acceleration = accel;
        TopSpeed = topSpeed;
        Reliability = reliability;
        Progress = 0;
        DisabledFor = 0;
    }

    public Car Clone()
    {
        // Kopierar bilen
        return new Car(Name, Acceleration, TopSpeed, Reliability);
    }

    public void StepMove(Random rand)
    {
        // Räknar ut hur mycket bilen rör sig
        double baseMove = rand.Next(4, 8);
        baseMove += Acceleration;
        baseMove += (TopSpeed / 50.0) * (rand.NextDouble() * 0.6 + 0.7);

        double reliabilityFactor = 1.0 - (100 - Reliability) / 200.0;
        double moveThisTick = baseMove * reliabilityFactor;

        double r = rand.NextDouble();
        if (r < 0.03 * (100 - Reliability) / 50.0)
        {
            int loss = rand.Next(4, 12);
            Progress = Math.Max(0, Progress - loss);
            DisabledFor = rand.Next(1, 4);
        }
        else if (r > 0.97)
        {
            int boost = rand.Next(6, 14);
            Progress += boost;
        }
        else
        {
            int add = Math.Max(1, (int)Math.Round(moveThisTick));
            Progress += add;
        }

        if (Progress > 100) Progress = 100;
    }
}
