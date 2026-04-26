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
}