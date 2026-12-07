namespace QueteFonctions
{
    internal class Program
    {
        static int ExperienceRequise(int niveau)
        {
            int xp = 20 * niveau * niveau + 30 * niveau + 50;
            return xp;
        }

        static void Main(string[] args)
        {
            Console.Write("Entrez un niveau : ");
            int niveau = int.Parse(Console.ReadLine());

            Console.WriteLine($"Pour atteindre le niveau {niveau}, il faut {ExperienceRequise(niveau)} XP.");
        }
    }
}
