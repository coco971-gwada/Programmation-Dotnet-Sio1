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
        static int NextPlayer(int player)
        {
            if (player == 1)
            {
                return 2;
            }
            else
            {
                return 1;
            }
        }

        static bool IsFull(int[,] tab, int colonne)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                if (tab[i, colonne] == 0)
                {
                    return false;
                }
            }
            return true;
        }

        static void PlayColumn(int[,] tab, int colonne, int player)
        {
            for (int i = 0; i < tab.GetLength(1); i++)
            {
                if (tab[i,colonne] == 0)
                {
                    tab[i, colonne] = player;
                    break;
                }
            }
        }
        /*static bool VerticalAlign(int[,] gameTab)
        {

        }
        static bool HorizontalAlign(int[,] gameTab) { }*/

        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            int player = 1;
            NewGame(gameTab);
 
            gameTab[5, 0] = 1;
            DisplayGame(gameTab);
            int Player = NextPlayer(1);
            Console.WriteLine(IsFull(gameTab, 0)    );
            PlayColumn(gameTab, 0, Player);


            //player = NextPlayer(player); 

        }
    }
}
