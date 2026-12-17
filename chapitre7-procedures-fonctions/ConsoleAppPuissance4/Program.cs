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
            for (int i = tab.GetLength(0) - 1; i >= 0; i--)
            {
                if (tab[i, colonne] == 0)
                {
                    tab[i, colonne] = player;
                    break;
                }
            }
        }
        // Vérifie si 4 pions sont alignés verticalement
        static bool VerticalAlign(int[,] gameTab)
        {
            bool resultat = false;
            for (int i =0; i <= gameTab.GetLength(0); i++)
            {
                for (int j = 0; j <= gameTab.GetLength(1); j++)
                {
                    if (i + 3 < gameTab.GetLength(0) && j + 3 < gameTab.GetLength(1))
                    {
                        if (gameTab[i, j] != 0 &&
                            gameTab[i, j] == gameTab[i + 1, j] &&
                            gameTab[i, j] == gameTab[i + 2, j] &&
                            gameTab[i, j] == gameTab[i + 3, j])
                        {
                            resultat = true;
                        }
                    }
                }
            }
            
            return resultat;
        }
        // Vérifie si 4 pions sont alignés horizontalement 
        static bool HorizontalAlign(int[,] gameTab) { 
            bool resultat = false;
            for (int i = 0; i < gameTab.GetLength(0); i++)
            {
                for (int j = 0; j < gameTab.GetLength(1); j++)
                {
                    if (j + 3 < gameTab.GetLength(1))
                    {
                        if (gameTab[i, j] != 0 & gameTab[i, j] == gameTab[i, j + 1] & gameTab[i, j] == gameTab[i, j + 2] & gameTab[i, j] == gameTab[i, j + 3])
                        {
                            resultat = true;
                        }
                    }
                }
            }

            return resultat;

        }
        static bool DiagonaleDroiteAlign(int[,] gameTab)
        {
            bool resultat = false;
            for (int i = 0; i < gameTab.GetLength(0) - 3; i++)
            {
                for (int j = 0; j < gameTab.GetLength(1) - 3; j++)
                {
                    if (gameTab[i, j] != 0 && gameTab[i, j] == gameTab[i + 1, j + 1] && gameTab[i, j] == gameTab[i + 2, j + 2] && gameTab[i, j] == gameTab[i + 3, j + 3])
                    {
                        resultat = true;
                    }
                }
            }

            return resultat;
        }

        static bool DiagonaleGaucheAlign(int[,] gameTab)
        {
            bool resultat = false;  
            for (int i = 0; i < gameTab.GetLength(0) - 3; i++)
            {
                for (int j = 3; j < gameTab.GetLength(1); j++)
                {
                    if (gameTab[i, j] != 0 && gameTab[i, j] == gameTab[i + 1, j - 1] && gameTab[i, j] == gameTab[i + 2, j - 2] && gameTab[i, j] == gameTab[i + 3, j - 3])
                    {
                        resultat = true;
                    }
                }
            }
            return resultat;    
        }

        static bool Win(int[,] gameTab)
        {
            if (VerticalAlign(gameTab) || HorizontalAlign(gameTab) || DiagonaleDroiteAlign(gameTab) || DiagonaleGaucheAlign(gameTab))
            {
                
                return true;
            }
            else
            {
                return false;
            }
        } 



        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            int player = 1;
            NewGame(gameTab);

            bool gameOver = false;
            int numberOfMoves = 0;

            while (!gameOver)
            {
                Console.Clear();
                DisplayGame(gameTab);
                Console.Write($"Joueur {player}, choisissez une colonne (1-7) : ");

                if (!int.TryParse(Console.ReadLine(),out int column) || column < 1 || column > gameTab.GetLength(1))
                {
                    Console.WriteLine("Choisissez un nombre entre 1 et 7.");
                    continue;
                }

                column--;
                if (IsFull(gameTab, column))
                {
                    Console.WriteLine("Cette colonne est pleine.");
                    continue;
                }

                PlayColumn(gameTab, column, player);
                numberOfMoves++;

                if (Win(gameTab))
                {
                    Console.Clear();
                    DisplayGame(gameTab);
                    Console.WriteLine($"Le joueur {player} a gagné !");
                    gameOver = true;
                }
                else if (numberOfMoves == gameTab.GetLength(0) * gameTab.GetLength(1))
                {
                    Console.Clear();
                    DisplayGame(gameTab);
                    Console.WriteLine("Match nul !");
                    gameOver = true;
                }
                else
                {
                    player = NextPlayer(player);
                }
            }

        }
    }
}
