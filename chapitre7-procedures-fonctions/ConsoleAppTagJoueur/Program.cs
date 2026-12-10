namespace ConsoleAppTagJoueur
{
    internal class Program
    {
        static void Tag (string pseudo, string classe, string serveur)
        {

            Console.WriteLine("Veuillez entrer votre pseudo :");
            pseudo = Console.ReadLine();
            Console.WriteLine("Veuillez entrer votre classe :");
            classe = Console.ReadLine();
            Console.WriteLine("Veuiller entre votre serveur");
            serveur = Console.ReadLine();
            Console.WriteLine($"Votre tag est {pseudo}.{classe}@{serveur}");
        }

        static void Main(string[] args)
        {
            string pseudo = "";
            string classe = "";
            string serveur = "";
            Tag(pseudo, classe, serveur);
        }
    }
         
}
