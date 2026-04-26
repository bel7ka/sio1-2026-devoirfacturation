using System.Text;
namespace ProjetFacturationConsole.App;

public class Facture : DocumentCommercial
{
    private DateTime dateEcheance;
    private string statut;

    public Facture(string numero, DateTime dateEmission, DateTime dateEcheance, string statut)
        : base(numero, dateEmission)
    {
        this.dateEcheance = dateEcheance;
        this.statut = statut;
    }

    public override void AfficherFacture() { }
    public override void AfficherFacture()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("FACTURE");
        sb.AppendLine($"Numéro : {numero}");
        sb.AppendLine($"Date d'émission : {dateEmission.ToShortDateString()}");
        sb.AppendLine($"Date d'échéance : {dateEcheance.ToShortDateString()}");
        sb.AppendLine($"Statut : {statut}");

        sb.AppendLine("Entreprise :");
        if (entreprise != null) entreprise.AfficherInfos(); // Ici on appelle l'affichage de l'entreprise

        sb.AppendLine("Client :");
        if (client != null) client.AfficherInfos(); // Ici on appelle l'affichage du client

        sb.AppendLine("Lignes :");
        int i = 1;
        foreach (var ligne in lignes)
        {
            // Pour simplifier l'étape 3, on affiche les totaux de la ligne
            sb.AppendLine($"{i}. Ligne - Total HT : {ligne.CalculerTotalHT()} - Total TTC : {ligne.CalculerTotalTTC()}");
            i++;
        }

        sb.AppendLine($"Total HT : {CalculerTotalHT()}");
        sb.AppendLine($"Total TVA : {CalculerTotalTVA()}");
        sb.AppendLine($"Total TTC : {CalculerTotalTTC()}");

        Console.WriteLine(sb.ToString());
    }
}