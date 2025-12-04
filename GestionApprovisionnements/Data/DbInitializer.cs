using GestionApprovisionnements.Models;

namespace GestionApprovisionnements.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
            => Initialize(context, force: false);

        public static void Initialize(ApplicationDbContext context, bool force)
        {
            context.Database.EnsureCreated();

            if (force)
            {
                context.LignesApprovisionnement.RemoveRange(context.LignesApprovisionnement);
                context.Approvisionnements.RemoveRange(context.Approvisionnements);
                context.SaveChanges();
            }

            Fournisseur[] fournisseurs;
            if (!context.Fournisseurs.Any())
            {
                fournisseurs = new Fournisseur[]
                {
                    new Fournisseur
                    {
                        Nom = "Textiles Dakar SARL",
                        Adresse = "Zone Industrielle, Dakar",
                        Telephone = "+221 33 123 45 67",
                        Email = "contact@textilesdakar.sn"
                    },
                    new Fournisseur
                    {
                        Nom = "Mercerie Centrale",
                        Adresse = "Avenue Blaise Diagne, Dakar",
                        Telephone = "+221 33 987 65 43",
                        Email = "info@merceriecentrale.sn"
                    },
                    new Fournisseur
                    {
                        Nom = "Tissus Premium",
                        Adresse = "Marché Sandaga, Dakar",
                        Telephone = "+221 77 555 44 33",
                        Email = "ventes@tissuspremium.sn"
                    }
                };
                context.Fournisseurs.AddRange(fournisseurs);
                context.SaveChanges();
                fournisseurs = context.Fournisseurs.ToArray();
            }
            else
            {
                fournisseurs = context.Fournisseurs.OrderBy(f => f.Id).ToArray();
            }

            Article[] articles;
            if (!context.Articles.Any())
            {
                articles = new Article[]
                {
                    new Article { Nom = "Tissu Bazin Riche", Description = "Bazin de qualité supérieure", PrixUnitaire = 15000, StockActuel = 100 },
                    new Article { Nom = "Tissu Wax Hollandais", Description = "Wax authentique", PrixUnitaire = 8000, StockActuel = 200 },
                    new Article { Nom = "Fil à coudre (lot)", Description = "Lot de 12 bobines", PrixUnitaire = 2500, StockActuel = 50 },
                    new Article { Nom = "Boutons (paquet 100)", Description = "Boutons assortis", PrixUnitaire = 1500, StockActuel = 80 },
                    new Article { Nom = "Fermeture éclair 20cm", Description = "Fermetures diverses couleurs", PrixUnitaire = 500, StockActuel = 150 },
                    new Article { Nom = "Dentelle brodée (mètre)", Description = "Dentelle de qualité", PrixUnitaire = 3000, StockActuel = 75 },
                    new Article { Nom = "Tissu Thioup", Description = "Tissu traditionnel", PrixUnitaire = 12000, StockActuel = 60 },
                    new Article { Nom = "Perles décoratives (sachet)", Description = "Perles pour broderie", PrixUnitaire = 2000, StockActuel = 40 }
                };
                context.Articles.AddRange(articles);
                context.SaveChanges();
                articles = context.Articles.ToArray();
            }
            else
            {
                articles = context.Articles.OrderBy(a => a.Id).ToArray();
            }

            var approvisionnements = new List<Approvisionnement>
            {
                new Approvisionnement
                {
                    Reference = "APP-2023-001",
                    DateApprovisionnement = new DateTime(2023, 4, 15),
                    FournisseurId = fournisseurs[0].Id,
                    Statut = StatutApprovisionnement.Recu,
                    Observations = "Commande urgente",
                    Lignes = new List<LigneApprovisionnement>
                    {
                        new LigneApprovisionnement { ArticleId = articles[0].Id, Quantite = 10, PrixUnitaire = 20000 },
                        new LigneApprovisionnement { ArticleId = articles[1].Id, Quantite = 10, PrixUnitaire = 15000 },
                        new LigneApprovisionnement { ArticleId = articles[6].Id, Quantite = 20, PrixUnitaire = 20000 }
                    }
                },
                new Approvisionnement
                {
                    Reference = "APP-2023-002",
                    DateApprovisionnement = new DateTime(2023, 4, 10),
                    FournisseurId = fournisseurs[1].Id,
                    Statut = StatutApprovisionnement.Recu,
                    Observations = "Réapprovisionnement mensuel",
                    Lignes = new List<LigneApprovisionnement>
                    {
                        new LigneApprovisionnement { ArticleId = articles[2].Id, Quantite = 1, PrixUnitaire = 50000 },
                        new LigneApprovisionnement { ArticleId = articles[3].Id, Quantite = 1, PrixUnitaire = 40000 },
                        new LigneApprovisionnement { ArticleId = articles[4].Id, Quantite = 1, PrixUnitaire = 30000 },
                        new LigneApprovisionnement { ArticleId = articles[5].Id, Quantite = 1, PrixUnitaire = 25000 },
                        new LigneApprovisionnement { ArticleId = articles[7].Id, Quantite = 1, PrixUnitaire = 50000 },
                        new LigneApprovisionnement { ArticleId = articles[1].Id, Quantite = 1, PrixUnitaire = 125000 }
                    }
                },
                new Approvisionnement
                {
                    Reference = "APP-2023-003",
                    DateApprovisionnement = new DateTime(2023, 4, 5),
                    FournisseurId = fournisseurs[2].Id,
                    Statut = StatutApprovisionnement.EnAttente,
                    Observations = "En cours de livraison",
                    Lignes = new List<LigneApprovisionnement>
                    {
                        new LigneApprovisionnement { ArticleId = articles[0].Id, Quantite = 10, PrixUnitaire = 30000 },
                        new LigneApprovisionnement { ArticleId = articles[7].Id, Quantite = 15, PrixUnitaire = 10000 }
                    }
                },
                new Approvisionnement
                {
                    Reference = "APP-2023-004",
                    DateApprovisionnement = new DateTime(2023, 4, 1),
                    FournisseurId = fournisseurs[0].Id,
                    Statut = StatutApprovisionnement.Recu,
                    Observations = "",
                    Lignes = new List<LigneApprovisionnement>
                    {
                        new LigneApprovisionnement { ArticleId = articles[1].Id, Quantite = 10, PrixUnitaire = 20000 },
                        new LigneApprovisionnement { ArticleId = articles[6].Id, Quantite = 5, PrixUnitaire = 40000 },
                        new LigneApprovisionnement { ArticleId = articles[5].Id, Quantite = 10, PrixUnitaire = 8000 },
                        new LigneApprovisionnement { ArticleId = articles[2].Id, Quantite = 20, PrixUnitaire = 10000 }
                    }
                },
                new Approvisionnement
                {
                    Reference = "APP-2023-005",
                    DateApprovisionnement = new DateTime(2023, 3, 25),
                    FournisseurId = fournisseurs[1].Id,
                    Statut = StatutApprovisionnement.Recu,
                    Observations = "Commande spéciale client",
                    Lignes = new List<LigneApprovisionnement>
                    {
                        new LigneApprovisionnement { ArticleId = articles[0].Id, Quantite = 1, PrixUnitaire = 100000 },
                        new LigneApprovisionnement { ArticleId = articles[2].Id, Quantite = 1, PrixUnitaire = 70000 },
                        new LigneApprovisionnement { ArticleId = articles[3].Id, Quantite = 1, PrixUnitaire = 50000 },
                        new LigneApprovisionnement { ArticleId = articles[4].Id, Quantite = 1, PrixUnitaire = 80000 },
                        new LigneApprovisionnement { ArticleId = articles[5].Id, Quantite = 1, PrixUnitaire = 120000 },
                        new LigneApprovisionnement { ArticleId = articles[7].Id, Quantite = 1, PrixUnitaire = 10000 }
                    }
                },
                new Approvisionnement
                {
                    Reference = "APP-2023-006",
                    DateApprovisionnement = new DateTime(2023, 2, 18),
                    FournisseurId = fournisseurs[2].Id,
                    Statut = StatutApprovisionnement.Recu,
                    Observations = "Livraison partielle reçue",
                    Lignes = new List<LigneApprovisionnement>
                    {
                        new LigneApprovisionnement { ArticleId = articles[1].Id, Quantite = 40, PrixUnitaire = 8200 },
                        new LigneApprovisionnement { ArticleId = articles[7].Id, Quantite = 10, PrixUnitaire = 2100 }
                    }
                },
                new Approvisionnement
                {
                    Reference = "APP-2023-007",
                    DateApprovisionnement = new DateTime(2023, 1, 30),
                    FournisseurId = fournisseurs[0].Id,
                    Statut = StatutApprovisionnement.Recu,
                    Observations = "Commande promotionnelle",
                    Lignes = new List<LigneApprovisionnement>
                    {
                        new LigneApprovisionnement { ArticleId = articles[6].Id, Quantite = 10, PrixUnitaire = 12500 },
                        new LigneApprovisionnement { ArticleId = articles[5].Id, Quantite = 20, PrixUnitaire = 3100 }
                    }
                }
            };

            foreach (var appro in approvisionnements)
            {
                appro.MontantTotal = appro.Lignes.Sum(l => l.Quantite * l.PrixUnitaire);
            }

            if (!context.Approvisionnements.Any())
            {
                context.Approvisionnements.AddRange(approvisionnements);
                context.SaveChanges();
            }
        }
    }
}
