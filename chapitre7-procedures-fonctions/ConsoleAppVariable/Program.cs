namespace ConsoleAppVariable
{
    internal class Program
    {
        static int Equation()
        {
            int a = 2, b = 4, c = 5, x = 2, result;
            result = a * x * x + b * x + c;
            return result;
        }

        static int Bonus(int niveau)
        {
            int bonus = niveau * 2;

            return bonus;


        static void Main(string[] args)
            {
             int resultat;
             resultat = Equation();
             Console.WriteLine("Résultat : {0}", resultat);
            

            }

        }
    }
}