using System;
using System.Collections.Generic;
using System.IO;

namespace GestionBibliotheque
{
    public class Bibliotheque
    {
        private readonly List<Document> documents = new List<Document>();

        public void AjouterDocument(Document d)
        {
            documents.Add(d);
        }

        public void SupprimerDocument(Guid id)
        {
            Document? doc = documents.Find(x => x.Id == id);
            if (doc == null)
                throw new DocumentNonTrouveException("Document introuvable !");
            documents.Remove(doc);
        }

        public List<Document> Rechercher(string motCle)
        {
            var result = documents.FindAll(d =>
                d.Titre.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
                d.Auteur.Contains(motCle, StringComparison.OrdinalIgnoreCase));

            if (result.Count == 0)
                throw new DocumentNonTrouveException("Aucun document trouvé !");
            return result;
        }

        public void AfficherTous()
        {
            if (documents.Count == 0)
            {
                Console.WriteLine("La bibliothèque est vide.");
                return;
            }

            foreach (var doc in documents)
                doc.AfficherDetails();
        }

        public void Sauvegarder(string chemin)
        {
            try
            {
                using FileStream fs = new FileStream(chemin, FileMode.Create);
                using StreamWriter writer = new StreamWriter(fs);

                foreach (var doc in documents)
                {
                    switch (doc)
                    {
                        case Livre l:
                            writer.WriteLine($"LIVRE;{l.Id};{l.Titre};{l.Auteur};{l.Annee};{l.NombrePages}");
                            break;
                        case Magazine m:
                            writer.WriteLine($"MAGAZINE;{m.Id};{m.Titre};{m.Auteur};{m.Annee};{m.Numero}");
                            break;
                        case DocumentPDF p:
                            writer.WriteLine($"PDF;{p.Id};{p.Titre};{p.Auteur};{p.Annee};{p.TailleEnMo}");
                            break;
                    }
                }

                Console.WriteLine("Sauvegarde effectuée !");
            }
            catch (IOException)
            {
                Console.WriteLine("Erreur d'accès au fichier !");
            }
        }

        public void Charger(string chemin)
        {
            if (!File.Exists(chemin))
                throw new FileNotFoundException("Fichier introuvable !");

            documents.Clear();

            try
            {
                using StreamReader reader = new StreamReader(chemin);
                string? ligne;

                while ((ligne = reader.ReadLine()) != null)
                {
                    string[] data = ligne.Split(';');

                    if (data.Length != 6)
                        throw new FormatException("Format de fichier incorrect !");

                    string type = data[0];
                    Guid id = Guid.Parse(data[1]);
                    string titre = data[2];
                    string auteur = data[3];
                    int annee = int.Parse(data[4]);

                    Document d = type switch
                    {
                        "LIVRE" => new Livre(titre, auteur, annee, int.Parse(data[5])) { Id = id },
                        "MAGAZINE" => new Magazine(titre, auteur, annee, int.Parse(data[5])) { Id = id },
                        "PDF" => new DocumentPDF(titre, auteur, annee, double.Parse(data[5])) { Id = id },
                        _ => throw new FormatException("Type inconnu !")
                    };

                    documents.Add(d);
                }

                Console.WriteLine(" Chargement terminé !");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }
    }
}
