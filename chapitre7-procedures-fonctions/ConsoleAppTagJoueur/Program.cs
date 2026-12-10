namespace ConsoleAppTagJoueur
{
    internal class Program
    {
        

        static string AfficherBlason(string prenom, string nom)
        {
            Console.WriteLine("Entrez le prénom :");
            prenom = Console.ReadLine();
            Console.WriteLine("Entrez le nom :");
            nom = Console.ReadLine();
            return $"Blason du héros : [{prenom[0]}.{nom[0]}]";
        }


        // Retourne le tag du joueur : pseudo.classe@serveur
        static string TagJoueur(string pseudo, string classe, string serveur)
        {
            string tag = pseudo + "." + classe + "@" + serveur;
            return tag;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Pseudo : ");
            string pseudo = Console.ReadLine();
            Console.WriteLine("Classe (guerrier, mage, voleur...) : ");
            string classe = Console.ReadLine();
            Console.WriteLine("Serveur : ");
            string serveur = Console.ReadLine();
            Console.WriteLine("Votre tag est {0}", TagJoueur(pseudo, classe, serveur));
           
            Console.WriteLine("Entrez le prénom :");
            string prenom = Console.ReadLine();
            Console.WriteLine("Entrez le nom :");
            string nom = Console.ReadLine();
            char initialePrenom = prenom[0];
            char initialeNom = nom[0];
            Console.WriteLine($"Blason du héros : [{initialePrenom}.{initialeNom}]");
        }

        static void AfficherFiche(string pseudo, string classe, string serveur, int niveau)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("=================================");
        }


    }
         
}
