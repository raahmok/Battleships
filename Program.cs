using System;


namespace ProgramovaciUloha
{
    class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player();

            //remove the comments below to test your strategies.
            IStrategy[] strategies =
            {
                new ExampleStrategy(), // 0 bodů
                new RandomStrategy(),                    // 3 body
                new NoDuplicateRandomStrategy(),         // 4 body
                new LinearStrategy(),                    // 4 body
                new NoDuplicateRandomHuntingStrategy(),  // 5 body
                new DitheredStrategy(),                  // 4 body
                new CustomStrategy(),                    // 1 až 3 bonusové body podle náročnosti na implementaci a úspěšnosti na počet tahů
                new ClaudeStrategy(),
                new GeminiStrategy()
            };
            float[] strategyResults = new float[strategies.Length];
            int gameCount = 100;
            int mapSize = 10;
            int howManyBeforeAfterGamesToOutput = 1; //the program will output the BEFORE/AFTER state of the map for each strategy
            //change this variable to see more or less of the games

            for (int i = 0; i < strategies.Length; i++)
            {
                player.ChangeStrategy(strategies[i]);
                Console.WriteLine(new string('-', ($"Testing {strategies[i].GetType().Name}:  \\/\\/").Length));
                Console.WriteLine($@"Testing {strategies[i].GetType().Name}:  \/\/");
                Console.WriteLine();
                strategyResults[i] = player.TestStrategy(gameCount, howManyBeforeAfterGamesToOutput, mapSize);
            }

            Console.WriteLine(new string('-', 52));
            Console.WriteLine($"Strategy performance results after {gameCount} games:  \\/\\/\n");

            for (int i = 0; i < strategies.Length; i++)
            {
                Console.WriteLine(i == 0 ? ' ' : '-');
                Console.WriteLine($"Average number of {strategies[i].GetType().Name} moves per game: {strategyResults[i]}");
            }

            Console.ReadKey();
        }
    }
}
