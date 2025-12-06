using System;
using System.Globalization;

namespace GestionBibliotheque
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Bibliotheque bib = new Bibliotheque();
            int choix;

            do
            {
                Console.WriteLine("\n===== MENU BIBLIOTHEQUE =====");
                Console.WriteLine("1. Ajouter un document");
                Console.WriteLine("2. Afficher tous les documents");
                Console.WriteLine("3. Rechercher par mot-clé");
                Console.WriteLine("4. Supprimer un document");
                Console.WriteLine("5. Sauvegarder dans un fichier");
                Console.WriteLine("6. Charger depuis un fichier");
                Console.WriteLine("7. Quitter");
                Console.Write("Choix : ");

                if (!int.TryParse(Console.ReadLine(), out choix))
                {
                    Console.WriteLine("Choix invalide.");
                    continue;
                }

                try
                {
                    switch (choix)
                    {
                        case 1:
                            AjouterDocumentUI(bib);
                            break;

                        case 2:
                            bib.AfficherTous();
                            break;

                        case 3:
                            Console.Write("Mot clé : ");
                            string? motCle = Console.ReadLine() ?? string.Empty;
                            var res = bib.Rechercher(motCle);
                            res.ForEach(d => d.AfficherDetails());
                            break;

                        case 4:
                            Console.Write("ID du document : ");
                            string? idStr = Console.ReadLine();
                            if (Guid.TryParse(idStr, out Guid id))
                            {
                                bib.SupprimerDocument(id);
                                Console.WriteLine("Document supprimé ");
                            }
                            else
                            {
                                Console.WriteLine("ID invalide.");
                            }
                            break;

                        case 5:
                            Console.Write("Chemin fichier : ");
                            string? cheminSave = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(cheminSave))
                                bib.Sauvegarder(cheminSave);
                            break;

                        case 6:
                            Console.Write("Chemin fichier : ");
                            string? cheminLoad = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(cheminLoad))
                                bib.Charger(cheminLoad);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(" Erreur : " + ex.Message);
                }

            } while (choix != 7);
        }

        static void AjouterDocumentUI(Bibliotheque bib)
        {
            Console.WriteLine("Type (1=livre, 2=magazine, 3=pdf): ");
            if (!int.TryParse(Console.ReadLine(), out int t))
            {
                Console.WriteLine("Type invalide.");
                return;
            }

            Console.Write("Titre : ");
            string? titre = Console.ReadLine() ?? string.Empty;

            Console.Write("Auteur : ");
            string? auteur = Console.ReadLine() ?? string.Empty;

            Console.Write("Année : ");
            if (!int.TryParse(Console.ReadLine(), out int annee))
            {
                Console.WriteLine("Année invalide.");
                return;
            }

            Document d = t switch
            {
                1 => new Livre(titre, auteur, annee, pages: DemanderInt("Nombre pages")),
                2 => new Magazine(titre, auteur, annee, numero: DemanderInt("Numéro")),
                3 => new DocumentPDF(titre, auteur, annee, taille: DemanderDouble("Taille en Mo")),
                _ => throw new Exception("Type invalide ")
            };

            bib.AjouterDocument(d);
            Console.WriteLine(" Document ajouté !");
        }

        static int DemanderInt(string msg)
        {
            Console.Write(msg + " : ");
            if (!int.TryParse(Console.ReadLine(), out int value))
            {
                Console.WriteLine("Valeur invalide, 0 par défaut.");
                return 0;
            }
            return value;
        }

        static double DemanderDouble(string msg)
        {
            Console.Write(msg + " : ");
            var input = Console.ReadLine();
            if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                return value;

            Console.WriteLine("Valeur invalide, 0 par défaut.");
            return 0.0;
        }
    }
}
