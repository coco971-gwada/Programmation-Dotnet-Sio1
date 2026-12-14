namespace ConsoleAppPuissance4
{
    internal class Program
    {
        static void NewGame(int[,] tab)
        {
            int[,] gameTab = new int[6, 7];
            for (int i = 0; i < gameTab.GetLength(0); i++)
            {
                for (int j = 0; j < gameTab.GetLength(1); j++)
                {
                    gameTab[i, j] = 0;
                }
            }

        }
        static void PlayerToChar(int player)
        {
            if (player == 1)
            {
                Console.Write("X");
            }
            else if (player == 2)
            {
                Console.Write("O");
            }
        }

        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            NewGame(gameTab);


        }
    }
}
