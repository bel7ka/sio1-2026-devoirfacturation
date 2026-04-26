namespace ProjetFacturationConsole.App;

class Program
{
    static void Main(string[] args)
    {
        static void Main(string[] args)
        {
            // Test simple pour vérifier que les classes existent et compilent
            Console.WriteLine("Test de la structure des classes...");

            LigneFacture ligne = new LigneFacture("Test", 1, 10.0m, 20.0m);
            Facture maFacture = new Facture("FAC001", DateTime.Now, DateTime.Now.AddDays(30), "Brouillon");

            Console.WriteLine("La structure est correcte et compile !");
            static void Main(string[] args)
            {
                // Création d'une ligne de test : 2 articles à 100€ HT (TVA 20%)
                LigneFacture l1 = new LigneFacture("PC Portable", 2, 100m, 20m);

                Console.WriteLine($"Total HT Ligne: {l1.CalculerTotalHT()}€"); // Doit afficher 200
                Console.WriteLine($"Total TTC Ligne: {l1.CalculerTotalTTC()}€"); // Doit afficher 240
            }
        }
    }
}
