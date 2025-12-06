using System;

namespace GestionBibliotheque
{
    public class DocumentPDF : Document
    {
        public double TailleEnMo { get; set; }

        public DocumentPDF(string titre, string auteur, int annee, double taille)
            : base(titre, auteur, annee)
        {
            TailleEnMo = taille;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[PDF] {Titre} - {Auteur} ({Annee}) - Taille : {TailleEnMo} Mo - ID={Id}");
        }
    }
}
