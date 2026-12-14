namespace ConsoleAppPuissance4
{
    internal class Program
    {
        static void NewGame(int[,] tab)
        {
            
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    tab[i, j] = 0;
                }
            }

        }
        static char PlayerToChar(int player)
        {
            if (player == 1)
            {
                return 'X';
            }
            else if (player == 2)
            {
                return 'O';
            }
            return ' ';
        }
        static void DisplayGame(int[,] tab)
        {
           
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                Console.WriteLine("+---+---+---+---+---+---+---+");

                Console.Write("|");
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    
                    Console.Write(PlayerToChar(tab[i, j]) + "  |");
                    

                }
            

                Console.WriteLine();
            }
        }
        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            NewGame(gameTab);
            gameTab[5, 0] = 1;
            DisplayGame(gameTab);

        }
    }
}
