namespace Snake
{
    public class Program
    {
        public static void Main()
        {
            var randomGenerator = new RandomGenerator();
            var consoleInput = new ConsoleSnakeGameInput();
            var consoleRenderer = new SnakeGameConsoleRenderer();
           var engine = new SnakeGameEngine(consoleRenderer,consoleInput, randomGenerator);
            engine.Run();
        }
    }
}
