using Microsoft.EntityFrameworkCore;
using Models;
using Models.Enums;

namespace Data
{
    public class GesCompteDbContext : DbContext
    {
        public DbSet<Compte> Comptes { get; set; } = null!;
        public DbSet<Transaction> Transactions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Compte>().ToTable("comptes");
            modelBuilder.Entity<Compte>().HasKey(c => c.Id);
            modelBuilder.Entity<Compte>().Property(c => c.NumeroCompte).IsRequired().HasMaxLength(20);
            modelBuilder.Entity<Compte>().Property(c => c.Titulaire).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Compte>().Property(c => c.Type).IsRequired();
            modelBuilder.Entity<Compte>().Property(c => c.Solde).IsRequired().HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Compte>().Property(c => c.DateCreation).IsRequired();
            modelBuilder.Entity<Compte>().Property(c => c.Statut).IsRequired();

            modelBuilder.Entity<Transaction>().ToTable("transactions");
            modelBuilder.Entity<Transaction>().HasKey(t => t.Id);
            modelBuilder.Entity<Transaction>().Property(t => t.IdTransaction).IsRequired().HasMaxLength(20);
            modelBuilder.Entity<Transaction>().Property(t => t.Date).IsRequired();
            modelBuilder.Entity<Transaction>().Property(t => t.Type).IsRequired();
            modelBuilder.Entity<Transaction>().Property(t => t.Montant).IsRequired().HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Transaction>().Property(t => t.SoldeApres).IsRequired().HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Transaction>().Property(t => t.Description).IsRequired().HasMaxLength(200);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Compte)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CompteId)
                .OnDelete(DeleteBehavior.Cascade);

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var comptes = new List<Compte>
            {
                new Compte
                {
                    Id = 1,
                    NumeroCompte = "C00123456",
                    Titulaire = "Amadou Diallo",
                    Type = TypeCompte.Epargne,
                    Solde = 1250000,
                    DateCreation = new DateTime(2023, 3, 15),
                    Statut = StatutCompte.Bloque,
                    DateDeblocage = new DateTime(2023, 4, 15)
                },
                new Compte
                {
                    Id = 2,
                    NumeroCompte = "C00123457",
                    Titulaire = "Fatou Ndiaye",
                    Type = TypeCompte.Courant,
                    Solde = 3750000,
                    DateCreation = new DateTime(2023, 1, 2),
                    Statut = StatutCompte.Actif
                },
                new Compte
                {
                    Id = 3,
                    NumeroCompte = "C00123458",
                    Titulaire = "Moussa Sow",
                    Type = TypeCompte.Epargne,
                    Solde = 850000,
                    DateCreation = new DateTime(2023, 4, 10),
                    Statut = StatutCompte.Actif
                },
                new Compte
                {
                    Id = 4,
                    NumeroCompte = "C00123459",
                    Titulaire = "Aissatou Diop",
                    Type = TypeCompte.Courant,
                    Solde = 2100000,
                    DateCreation = new DateTime(2023, 2, 22),
                    Statut = StatutCompte.Actif
                },
                new Compte
                {
                    Id = 5,
                    NumeroCompte = "C00123460",
                    Titulaire = "Ibrahima Sarr",
                    Type = TypeCompte.Epargne,
                    Solde = 1800000,
                    DateCreation = new DateTime(2023, 5, 5),
                    Statut = StatutCompte.Actif
                }
            };

            modelBuilder.Entity<Compte>().HasData(comptes);

            var transactionsCompte1 = new List<Transaction>
            {
                new Transaction { Id = 1, IdTransaction = "T00119", Date = new DateTime(2023, 3, 15), Type = TypeTransaction.Depot, Montant = 750000, SoldeApres = 750000, Description = "Dépôt initial", CompteId = 1 },
                new Transaction { Id = 2, IdTransaction = "T00120", Date = new DateTime(2023, 3, 20), Type = TypeTransaction.Retrait, Montant = 150000, SoldeApres = 600000, Description = "Paiement loyer", CompteId = 1 },
                new Transaction { Id = 3, IdTransaction = "T00121", Date = new DateTime(2023, 3, 28), Type = TypeTransaction.Retrait, Montant = 100000, SoldeApres = 500000, Description = "Retrait guichet", CompteId = 1 },
                new Transaction { Id = 4, IdTransaction = "T00122", Date = new DateTime(2023, 4, 5), Type = TypeTransaction.Depot, Montant = 500000, SoldeApres = 1000000, Description = "Virement salaire", CompteId = 1 },
                new Transaction { Id = 5, IdTransaction = "T00123", Date = new DateTime(2023, 4, 10), Type = TypeTransaction.Depot, Montant = 250000, SoldeApres = 1250000, Description = "Dépôt mensuel", CompteId = 1 },
                new Transaction { Id = 6, IdTransaction = "T00124", Date = new DateTime(2023, 4, 12), Type = TypeTransaction.Retrait, Montant = 50000, SoldeApres = 1200000, Description = "Achat fournitures", CompteId = 1 },
                new Transaction { Id = 7, IdTransaction = "T00125", Date = new DateTime(2023, 4, 15), Type = TypeTransaction.Depot, Montant = 100000, SoldeApres = 1300000, Description = "Remboursement prêt", CompteId = 1 },
                new Transaction { Id = 8, IdTransaction = "T00126", Date = new DateTime(2023, 4, 18), Type = TypeTransaction.Retrait, Montant = 75000, SoldeApres = 1225000, Description = "Retrait DAB", CompteId = 1 },
                new Transaction { Id = 9, IdTransaction = "T00127", Date = new DateTime(2023, 4, 20), Type = TypeTransaction.Depot, Montant = 200000, SoldeApres = 1425000, Description = "Dépôt espèces", CompteId = 1 },
                new Transaction { Id = 10, IdTransaction = "T00128", Date = new DateTime(2023, 4, 22), Type = TypeTransaction.Retrait, Montant = 125000, SoldeApres = 1300000, Description = "Paiement facture", CompteId = 1 },
                new Transaction { Id = 11, IdTransaction = "T00129", Date = new DateTime(2023, 4, 25), Type = TypeTransaction.Retrait, Montant = 50000, SoldeApres = 1250000, Description = "Courses alimentaires", CompteId = 1 },
                new Transaction { Id = 12, IdTransaction = "T00130", Date = new DateTime(2023, 4, 27), Type = TypeTransaction.Depot, Montant = 150000, SoldeApres = 1400000, Description = "Virement entrant", CompteId = 1 },
                new Transaction { Id = 13, IdTransaction = "T00131", Date = new DateTime(2023, 4, 28), Type = TypeTransaction.Retrait, Montant = 80000, SoldeApres = 1320000, Description = "Retrait guichet", CompteId = 1 },
                new Transaction { Id = 14, IdTransaction = "T00132", Date = new DateTime(2023, 4, 29), Type = TypeTransaction.Retrait, Montant = 70000, SoldeApres = 1250000, Description = "Paiement électricité", CompteId = 1 },
                new Transaction { Id = 15, IdTransaction = "T00133", Date = new DateTime(2023, 4, 30), Type = TypeTransaction.Depot, Montant = 100000, SoldeApres = 1350000, Description = "Dépôt mensuel", CompteId = 1 }
            };

            var transactionsCompte2 = new List<Transaction>
            {
                new Transaction { Id = 16, IdTransaction = "T00134", Date = new DateTime(2023, 1, 2), Type = TypeTransaction.Depot, Montant = 2000000, SoldeApres = 2000000, Description = "Dépôt initial", CompteId = 2 },
                new Transaction { Id = 17, IdTransaction = "T00135", Date = new DateTime(2023, 1, 5), Type = TypeTransaction.Depot, Montant = 500000, SoldeApres = 2500000, Description = "Virement salaire", CompteId = 2 },
                new Transaction { Id = 18, IdTransaction = "T00136", Date = new DateTime(2023, 1, 10), Type = TypeTransaction.Retrait, Montant = 300000, SoldeApres = 2200000, Description = "Paiement loyer", CompteId = 2 },
                new Transaction { Id = 19, IdTransaction = "T00137", Date = new DateTime(2023, 1, 15), Type = TypeTransaction.Retrait, Montant = 150000, SoldeApres = 2050000, Description = "Retrait DAB", CompteId = 2 },
                new Transaction { Id = 20, IdTransaction = "T00138", Date = new DateTime(2023, 2, 1), Type = TypeTransaction.Depot, Montant = 600000, SoldeApres = 2650000, Description = "Virement salaire", CompteId = 2 },
                new Transaction { Id = 21, IdTransaction = "T00139", Date = new DateTime(2023, 2, 5), Type = TypeTransaction.Retrait, Montant = 200000, SoldeApres = 2450000, Description = "Achat véhicule", CompteId = 2 },
                new Transaction { Id = 22, IdTransaction = "T00140", Date = new DateTime(2023, 2, 10), Type = TypeTransaction.Depot, Montant = 400000, SoldeApres = 2850000, Description = "Bonus annuel", CompteId = 2 },
                new Transaction { Id = 23, IdTransaction = "T00141", Date = new DateTime(2023, 2, 15), Type = TypeTransaction.Retrait, Montant = 100000, SoldeApres = 2750000, Description = "Courses mensuelles", CompteId = 2 },
                new Transaction { Id = 24, IdTransaction = "T00142", Date = new DateTime(2023, 3, 1), Type = TypeTransaction.Depot, Montant = 650000, SoldeApres = 3400000, Description = "Virement salaire", CompteId = 2 },
                new Transaction { Id = 25, IdTransaction = "T00143", Date = new DateTime(2023, 3, 5), Type = TypeTransaction.Retrait, Montant = 250000, SoldeApres = 3150000, Description = "Paiement assurance", CompteId = 2 },
                new Transaction { Id = 26, IdTransaction = "T00144", Date = new DateTime(2023, 3, 10), Type = TypeTransaction.Depot, Montant = 300000, SoldeApres = 3450000, Description = "Virement client", CompteId = 2 },
                new Transaction { Id = 27, IdTransaction = "T00145", Date = new DateTime(2023, 3, 15), Type = TypeTransaction.Retrait, Montant = 150000, SoldeApres = 3300000, Description = "Retrait guichet", CompteId = 2 },
                new Transaction { Id = 28, IdTransaction = "T00146", Date = new DateTime(2023, 4, 1), Type = TypeTransaction.Depot, Montant = 700000, SoldeApres = 4000000, Description = "Virement salaire", CompteId = 2 },
                new Transaction { Id = 29, IdTransaction = "T00147", Date = new DateTime(2023, 4, 5), Type = TypeTransaction.Retrait, Montant = 150000, SoldeApres = 3850000, Description = "Paiement factures", CompteId = 2 },
                new Transaction { Id = 30, IdTransaction = "T00148", Date = new DateTime(2023, 4, 10), Type = TypeTransaction.Retrait, Montant = 100000, SoldeApres = 3750000, Description = "Retrait DAB", CompteId = 2 }
            };

            var transactionsCompte3 = new List<Transaction>
            {
                new Transaction { Id = 31, IdTransaction = "T00149", Date = new DateTime(2023, 4, 10), Type = TypeTransaction.Depot, Montant = 500000, SoldeApres = 500000, Description = "Dépôt initial", CompteId = 3 },
                new Transaction { Id = 32, IdTransaction = "T00150", Date = new DateTime(2023, 4, 12), Type = TypeTransaction.Depot, Montant = 200000, SoldeApres = 700000, Description = "Virement salaire", CompteId = 3 },
                new Transaction { Id = 33, IdTransaction = "T00151", Date = new DateTime(2023, 4, 15), Type = TypeTransaction.Retrait, Montant = 50000, SoldeApres = 650000, Description = "Retrait DAB", CompteId = 3 },
                new Transaction { Id = 34, IdTransaction = "T00152", Date = new DateTime(2023, 4, 18), Type = TypeTransaction.Depot, Montant = 150000, SoldeApres = 800000, Description = "Dépôt espèces", CompteId = 3 },
                new Transaction { Id = 35, IdTransaction = "T00153", Date = new DateTime(2023, 4, 20), Type = TypeTransaction.Retrait, Montant = 100000, SoldeApres = 700000, Description = "Paiement loyer", CompteId = 3 },
                new Transaction { Id = 36, IdTransaction = "T00154", Date = new DateTime(2023, 4, 22), Type = TypeTransaction.Depot, Montant = 250000, SoldeApres = 950000, Description = "Virement entrant", CompteId = 3 },
                new Transaction { Id = 37, IdTransaction = "T00155", Date = new DateTime(2023, 4, 25), Type = TypeTransaction.Retrait, Montant = 75000, SoldeApres = 875000, Description = "Courses", CompteId = 3 },
                new Transaction { Id = 38, IdTransaction = "T00156", Date = new DateTime(2023, 4, 27), Type = TypeTransaction.Retrait, Montant = 50000, SoldeApres = 825000, Description = "Retrait guichet", CompteId = 3 },
                new Transaction { Id = 39, IdTransaction = "T00157", Date = new DateTime(2023, 4, 28), Type = TypeTransaction.Depot, Montant = 100000, SoldeApres = 925000, Description = "Dépôt mensuel", CompteId = 3 },
                new Transaction { Id = 40, IdTransaction = "T00158", Date = new DateTime(2023, 4, 29), Type = TypeTransaction.Retrait, Montant = 80000, SoldeApres = 845000, Description = "Paiement électricité", CompteId = 3 },
                new Transaction { Id = 41, IdTransaction = "T00159", Date = new DateTime(2023, 5, 1), Type = TypeTransaction.Depot, Montant = 150000, SoldeApres = 995000, Description = "Virement salaire", CompteId = 3 },
                new Transaction { Id = 42, IdTransaction = "T00160", Date = new DateTime(2023, 5, 3), Type = TypeTransaction.Retrait, Montant = 60000, SoldeApres = 935000, Description = "Retrait DAB", CompteId = 3 },
                new Transaction { Id = 43, IdTransaction = "T00161", Date = new DateTime(2023, 5, 5), Type = TypeTransaction.Retrait, Montant = 45000, SoldeApres = 890000, Description = "Paiement eau", CompteId = 3 },
                new Transaction { Id = 44, IdTransaction = "T00162", Date = new DateTime(2023, 5, 7), Type = TypeTransaction.Retrait, Montant = 40000, SoldeApres = 850000, Description = "Courses alimentaires", CompteId = 3 },
                new Transaction { Id = 45, IdTransaction = "T00163", Date = new DateTime(2023, 5, 10), Type = TypeTransaction.Depot, Montant = 100000, SoldeApres = 950000, Description = "Dépôt espèces", CompteId = 3 }
            };

            var transactionsCompte4 = new List<Transaction>
            {
                new Transaction { Id = 46, IdTransaction = "T00164", Date = new DateTime(2023, 2, 22), Type = TypeTransaction.Depot, Montant = 1500000, SoldeApres = 1500000, Description = "Dépôt initial", CompteId = 4 },
                new Transaction { Id = 47, IdTransaction = "T00165", Date = new DateTime(2023, 2, 25), Type = TypeTransaction.Depot, Montant = 400000, SoldeApres = 1900000, Description = "Virement salaire", CompteId = 4 },
                new Transaction { Id = 48, IdTransaction = "T00166", Date = new DateTime(2023, 3, 1), Type = TypeTransaction.Retrait, Montant = 200000, SoldeApres = 1700000, Description = "Paiement loyer", CompteId = 4 },
                new Transaction { Id = 49, IdTransaction = "T00167", Date = new DateTime(2023, 3, 5), Type = TypeTransaction.Retrait, Montant = 150000, SoldeApres = 1550000, Description = "Achat matériel", CompteId = 4 },
                new Transaction { Id = 50, IdTransaction = "T00168", Date = new DateTime(2023, 3, 10), Type = TypeTransaction.Depot, Montant = 500000, SoldeApres = 2050000, Description = "Virement client", CompteId = 4 },
                new Transaction { Id = 51, IdTransaction = "T00169", Date = new DateTime(2023, 3, 15), Type = TypeTransaction.Retrait, Montant = 100000, SoldeApres = 1950000, Description = "Retrait guichet", CompteId = 4 },
                new Transaction { Id = 52, IdTransaction = "T00170", Date = new DateTime(2023, 3, 20), Type = TypeTransaction.Depot, Montant = 300000, SoldeApres = 2250000, Description = "Dépôt espèces", CompteId = 4 },
                new Transaction { Id = 53, IdTransaction = "T00171", Date = new DateTime(2023, 3, 25), Type = TypeTransaction.Retrait, Montant = 180000, SoldeApres = 2070000, Description = "Paiement assurance", CompteId = 4 },
                new Transaction { Id = 54, IdTransaction = "T00172", Date = new DateTime(2023, 4, 1), Type = TypeTransaction.Depot, Montant = 450000, SoldeApres = 2520000, Description = "Virement salaire", CompteId = 4 },
                new Transaction { Id = 55, IdTransaction = "T00173", Date = new DateTime(2023, 4, 5), Type = TypeTransaction.Retrait, Montant = 120000, SoldeApres = 2400000, Description = "Courses mensuelles", CompteId = 4 },
                new Transaction { Id = 56, IdTransaction = "T00174", Date = new DateTime(2023, 4, 10), Type = TypeTransaction.Retrait, Montant = 90000, SoldeApres = 2310000, Description = "Paiement factures", CompteId = 4 },
                new Transaction { Id = 57, IdTransaction = "T00175", Date = new DateTime(2023, 4, 15), Type = TypeTransaction.Depot, Montant = 200000, SoldeApres = 2510000, Description = "Remboursement prêt", CompteId = 4 },
                new Transaction { Id = 58, IdTransaction = "T00176", Date = new DateTime(2023, 4, 20), Type = TypeTransaction.Retrait, Montant = 150000, SoldeApres = 2360000, Description = "Retrait DAB", CompteId = 4 },
                new Transaction { Id = 59, IdTransaction = "T00177", Date = new DateTime(2023, 4, 25), Type = TypeTransaction.Retrait, Montant = 160000, SoldeApres = 2200000, Description = "Paiement loyer", CompteId = 4 },
                new Transaction { Id = 60, IdTransaction = "T00178", Date = new DateTime(2023, 4, 28), Type = TypeTransaction.Retrait, Montant = 100000, SoldeApres = 2100000, Description = "Retrait guichet", CompteId = 4 }
            };

            var transactionsCompte5 = new List<Transaction>
            {
                new Transaction { Id = 61, IdTransaction = "T00179", Date = new DateTime(2023, 5, 5), Type = TypeTransaction.Depot, Montant = 1000000, SoldeApres = 1000000, Description = "Dépôt initial", CompteId = 5 },
                new Transaction { Id = 62, IdTransaction = "T00180", Date = new DateTime(2023, 5, 7), Type = TypeTransaction.Depot, Montant = 300000, SoldeApres = 1300000, Description = "Virement salaire", CompteId = 5 },
                new Transaction { Id = 63, IdTransaction = "T00181", Date = new DateTime(2023, 5, 10), Type = TypeTransaction.Retrait, Montant = 150000, SoldeApres = 1150000, Description = "Paiement loyer", CompteId = 5 },
                new Transaction { Id = 64, IdTransaction = "T00182", Date = new DateTime(2023, 5, 12), Type = TypeTransaction.Depot, Montant = 400000, SoldeApres = 1550000, Description = "Dépôt espèces", CompteId = 5 },
                new Transaction { Id = 65, IdTransaction = "T00183", Date = new DateTime(2023, 5, 15), Type = TypeTransaction.Retrait, Montant = 100000, SoldeApres = 1450000, Description = "Retrait DAB", CompteId = 5 },
                new Transaction { Id = 66, IdTransaction = "T00184", Date = new DateTime(2023, 5, 18), Type = TypeTransaction.Depot, Montant = 250000, SoldeApres = 1700000, Description = "Virement entrant", CompteId = 5 },
                new Transaction { Id = 67, IdTransaction = "T00185", Date = new DateTime(2023, 5, 20), Type = TypeTransaction.Retrait, Montant = 80000, SoldeApres = 1620000, Description = "Paiement électricité", CompteId = 5 },
                new Transaction { Id = 68, IdTransaction = "T00186", Date = new DateTime(2023, 5, 22), Type = TypeTransaction.Depot, Montant = 350000, SoldeApres = 1970000, Description = "Bonus mensuel", CompteId = 5 },
                new Transaction { Id = 69, IdTransaction = "T00187", Date = new DateTime(2023, 5, 25), Type = TypeTransaction.Retrait, Montant = 120000, SoldeApres = 1850000, Description = "Courses mensuelles", CompteId = 5 },
                new Transaction { Id = 70, IdTransaction = "T00188", Date = new DateTime(2023, 5, 27), Type = TypeTransaction.Retrait, Montant = 70000, SoldeApres = 1780000, Description = "Paiement eau", CompteId = 5 },
                new Transaction { Id = 71, IdTransaction = "T00189", Date = new DateTime(2023, 5, 28), Type = TypeTransaction.Depot, Montant = 200000, SoldeApres = 1980000, Description = "Dépôt mensuel", CompteId = 5 },
                new Transaction { Id = 72, IdTransaction = "T00190", Date = new DateTime(2023, 5, 29), Type = TypeTransaction.Retrait, Montant = 90000, SoldeApres = 1890000, Description = "Retrait guichet", CompteId = 5 },
                new Transaction { Id = 73, IdTransaction = "T00191", Date = new DateTime(2023, 5, 30), Type = TypeTransaction.Retrait, Montant = 60000, SoldeApres = 1830000, Description = "Paiement téléphone", CompteId = 5 },
                new Transaction { Id = 74, IdTransaction = "T00192", Date = new DateTime(2023, 6, 1), Type = TypeTransaction.Depot, Montant = 150000, SoldeApres = 1980000, Description = "Virement client", CompteId = 5 },
                new Transaction { Id = 75, IdTransaction = "T00193", Date = new DateTime(2023, 6, 3), Type = TypeTransaction.Retrait, Montant = 180000, SoldeApres = 1800000, Description = "Retrait DAB", CompteId = 5 }
            };

            modelBuilder.Entity<Transaction>().HasData(transactionsCompte1);
            modelBuilder.Entity<Transaction>().HasData(transactionsCompte2);
            modelBuilder.Entity<Transaction>().HasData(transactionsCompte3);
            modelBuilder.Entity<Transaction>().HasData(transactionsCompte4);
            modelBuilder.Entity<Transaction>().HasData(transactionsCompte5);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "Server=localhost;Port=3306;Database=gescompte;User=root;Password=;",
                new MySqlServerVersion(new Version(9, 1, 0))
            );
        }
    }
}