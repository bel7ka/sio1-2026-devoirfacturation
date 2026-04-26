namespace ProjetFacturationConsole.App;

public abstract class DocumentCommercial
{
    protected string numero;
    protected DateTime dateEmission;
    protected Client client;
    protected Entreprise entreprise;
    protected List<LigneFacture> lignes;

    public DocumentCommercial(string numero, DateTime dateEmission)
    {
        this.numero = numero;
        this.dateEmission = dateEmission;
        this.lignes = new List<LigneFacture>();
    }

    public abstract void AfficherFacture();
}