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
        }
    }
}
