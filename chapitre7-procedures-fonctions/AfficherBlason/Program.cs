namespace AfficherBlason
{
    internal class Program
    {
        static int ExperienceRequise(int niveau)
        {
            int niveau_superieur = niveau + 1;
            int xp = 20 * niveau * niveau + 30 * niveau + 50;
            int xp_sup = 20 * niveau_superieur * niveau_superieur + 30 * niveau_superieur + 50;
            return xp;
            
        }
        static int ExperienceRequiseNiveauSup(int niveau)
        {
            int niveau_superieur = niveau + 1;
            int xp_sup = 20 * niveau_superieur * niveau_superieur + 30 * niveau_superieur + 50;
            
            return xp_sup;
        }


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

        static void AfficherFiche(string pseudo, string classe, string serveur, int niveau)
        {
            Console.WriteLine("==============================");
            Console.WriteLine(TagJoueur(pseudo, classe, serveur));
            Console.WriteLine($"Niveau : {niveau}");
            Console.WriteLine($"XP pour le niveau suivant : {ExperienceRequiseNiveauSup(niveau)}");
            Console.WriteLine("==============================");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Pseudo : ");
            string pseudo = Console.ReadLine();
            Console.WriteLine("Classe (guerrier, mage, voleur...) : ");
            string classe = Console.ReadLine();
            Console.WriteLine("Serveur : ");
            string serveur = Console.ReadLine();

            Console.Write("Entrez un niveau : ");
            int niveau = int.Parse(Console.ReadLine());

            AfficherFiche(pseudo, classe, serveur, niveau);

            Console.WriteLine("Entrez le prénom :");
            string prenom = Console.ReadLine();
            Console.WriteLine("Entrez le nom :");
            string nom = Console.ReadLine();
            char initialePrenom = prenom[0];
            char initialeNom = nom[0];
            Console.WriteLine($"Blason du héros : [{initialePrenom}.{initialeNom}]");
        }

    }
}
