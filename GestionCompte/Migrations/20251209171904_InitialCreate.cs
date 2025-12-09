using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GestionCompte.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "comptes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NumeroCompte = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Titulaire = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Solde = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Statut = table.Column<int>(type: "int", nullable: false),
                    DateDeblocage = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_comptes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdTransaction = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Date = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Montant = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SoldeApres = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CompteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_transactions_comptes_CompteId",
                        column: x => x.CompteId,
                        principalTable: "comptes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "comptes",
                columns: new[] { "Id", "DateCreation", "DateDeblocage", "NumeroCompte", "Solde", "Statut", "Titulaire", "Type" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "C00123456", 1250000m, 1, "Amadou Diallo", 0 },
                    { 2, new DateTime(2023, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "C00123457", 3750000m, 0, "Fatou Ndiaye", 1 },
                    { 3, new DateTime(2023, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "C00123458", 850000m, 0, "Moussa Sow", 0 },
                    { 4, new DateTime(2023, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "C00123459", 2100000m, 0, "Aissatou Diop", 1 },
                    { 5, new DateTime(2023, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "C00123460", 1800000m, 0, "Ibrahima Sarr", 0 }
                });

            migrationBuilder.InsertData(
                table: "transactions",
                columns: new[] { "Id", "CompteId", "Date", "Description", "IdTransaction", "Montant", "SoldeApres", "Type" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt initial", "T00119", 750000m, 750000m, 0 },
                    { 2, 1, new DateTime(2023, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement loyer", "T00120", 150000m, 600000m, 1 },
                    { 3, 1, new DateTime(2023, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait guichet", "T00121", 100000m, 500000m, 1 },
                    { 4, 1, new DateTime(2023, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement salaire", "T00122", 500000m, 1000000m, 0 },
                    { 5, 1, new DateTime(2023, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt mensuel", "T00123", 250000m, 1250000m, 0 },
                    { 6, 1, new DateTime(2023, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Achat fournitures", "T00124", 50000m, 1200000m, 1 },
                    { 7, 1, new DateTime(2023, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Remboursement prêt", "T00125", 100000m, 1300000m, 0 },
                    { 8, 1, new DateTime(2023, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait DAB", "T00126", 75000m, 1225000m, 1 },
                    { 9, 1, new DateTime(2023, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt espèces", "T00127", 200000m, 1425000m, 0 },
                    { 10, 1, new DateTime(2023, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement facture", "T00128", 125000m, 1300000m, 1 },
                    { 11, 1, new DateTime(2023, 4, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Courses alimentaires", "T00129", 50000m, 1250000m, 1 },
                    { 12, 1, new DateTime(2023, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement entrant", "T00130", 150000m, 1400000m, 0 },
                    { 13, 1, new DateTime(2023, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait guichet", "T00131", 80000m, 1320000m, 1 },
                    { 14, 1, new DateTime(2023, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement électricité", "T00132", 70000m, 1250000m, 1 },
                    { 15, 1, new DateTime(2023, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt mensuel", "T00133", 100000m, 1350000m, 0 },
                    { 16, 2, new DateTime(2023, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt initial", "T00134", 2000000m, 2000000m, 0 },
                    { 17, 2, new DateTime(2023, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement salaire", "T00135", 500000m, 2500000m, 0 },
                    { 18, 2, new DateTime(2023, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement loyer", "T00136", 300000m, 2200000m, 1 },
                    { 19, 2, new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait DAB", "T00137", 150000m, 2050000m, 1 },
                    { 20, 2, new DateTime(2023, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement salaire", "T00138", 600000m, 2650000m, 0 },
                    { 21, 2, new DateTime(2023, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Achat véhicule", "T00139", 200000m, 2450000m, 1 },
                    { 22, 2, new DateTime(2023, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bonus annuel", "T00140", 400000m, 2850000m, 0 },
                    { 23, 2, new DateTime(2023, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Courses mensuelles", "T00141", 100000m, 2750000m, 1 },
                    { 24, 2, new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement salaire", "T00142", 650000m, 3400000m, 0 },
                    { 25, 2, new DateTime(2023, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement assurance", "T00143", 250000m, 3150000m, 1 },
                    { 26, 2, new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement client", "T00144", 300000m, 3450000m, 0 },
                    { 27, 2, new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait guichet", "T00145", 150000m, 3300000m, 1 },
                    { 28, 2, new DateTime(2023, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement salaire", "T00146", 700000m, 4000000m, 0 },
                    { 29, 2, new DateTime(2023, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement factures", "T00147", 150000m, 3850000m, 1 },
                    { 30, 2, new DateTime(2023, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait DAB", "T00148", 100000m, 3750000m, 1 },
                    { 31, 3, new DateTime(2023, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt initial", "T00149", 500000m, 500000m, 0 },
                    { 32, 3, new DateTime(2023, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement salaire", "T00150", 200000m, 700000m, 0 },
                    { 33, 3, new DateTime(2023, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait DAB", "T00151", 50000m, 650000m, 1 },
                    { 34, 3, new DateTime(2023, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt espèces", "T00152", 150000m, 800000m, 0 },
                    { 35, 3, new DateTime(2023, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement loyer", "T00153", 100000m, 700000m, 1 },
                    { 36, 3, new DateTime(2023, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement entrant", "T00154", 250000m, 950000m, 0 },
                    { 37, 3, new DateTime(2023, 4, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Courses", "T00155", 75000m, 875000m, 1 },
                    { 38, 3, new DateTime(2023, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait guichet", "T00156", 50000m, 825000m, 1 },
                    { 39, 3, new DateTime(2023, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt mensuel", "T00157", 100000m, 925000m, 0 },
                    { 40, 3, new DateTime(2023, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement électricité", "T00158", 80000m, 845000m, 1 },
                    { 41, 3, new DateTime(2023, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement salaire", "T00159", 150000m, 995000m, 0 },
                    { 42, 3, new DateTime(2023, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait DAB", "T00160", 60000m, 935000m, 1 },
                    { 43, 3, new DateTime(2023, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement eau", "T00161", 45000m, 890000m, 1 },
                    { 44, 3, new DateTime(2023, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Courses alimentaires", "T00162", 40000m, 850000m, 1 },
                    { 45, 3, new DateTime(2023, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt espèces", "T00163", 100000m, 950000m, 0 },
                    { 46, 4, new DateTime(2023, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt initial", "T00164", 1500000m, 1500000m, 0 },
                    { 47, 4, new DateTime(2023, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement salaire", "T00165", 400000m, 1900000m, 0 },
                    { 48, 4, new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement loyer", "T00166", 200000m, 1700000m, 1 },
                    { 49, 4, new DateTime(2023, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Achat matériel", "T00167", 150000m, 1550000m, 1 },
                    { 50, 4, new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement client", "T00168", 500000m, 2050000m, 0 },
                    { 51, 4, new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait guichet", "T00169", 100000m, 1950000m, 1 },
                    { 52, 4, new DateTime(2023, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt espèces", "T00170", 300000m, 2250000m, 0 },
                    { 53, 4, new DateTime(2023, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement assurance", "T00171", 180000m, 2070000m, 1 },
                    { 54, 4, new DateTime(2023, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement salaire", "T00172", 450000m, 2520000m, 0 },
                    { 55, 4, new DateTime(2023, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Courses mensuelles", "T00173", 120000m, 2400000m, 1 },
                    { 56, 4, new DateTime(2023, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement factures", "T00174", 90000m, 2310000m, 1 },
                    { 57, 4, new DateTime(2023, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Remboursement prêt", "T00175", 200000m, 2510000m, 0 },
                    { 58, 4, new DateTime(2023, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait DAB", "T00176", 150000m, 2360000m, 1 },
                    { 59, 4, new DateTime(2023, 4, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement loyer", "T00177", 160000m, 2200000m, 1 },
                    { 60, 4, new DateTime(2023, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait guichet", "T00178", 100000m, 2100000m, 1 },
                    { 61, 5, new DateTime(2023, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt initial", "T00179", 1000000m, 1000000m, 0 },
                    { 62, 5, new DateTime(2023, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement salaire", "T00180", 300000m, 1300000m, 0 },
                    { 63, 5, new DateTime(2023, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement loyer", "T00181", 150000m, 1150000m, 1 },
                    { 64, 5, new DateTime(2023, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt espèces", "T00182", 400000m, 1550000m, 0 },
                    { 65, 5, new DateTime(2023, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait DAB", "T00183", 100000m, 1450000m, 1 },
                    { 66, 5, new DateTime(2023, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement entrant", "T00184", 250000m, 1700000m, 0 },
                    { 67, 5, new DateTime(2023, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement électricité", "T00185", 80000m, 1620000m, 1 },
                    { 68, 5, new DateTime(2023, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bonus mensuel", "T00186", 350000m, 1970000m, 0 },
                    { 69, 5, new DateTime(2023, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Courses mensuelles", "T00187", 120000m, 1850000m, 1 },
                    { 70, 5, new DateTime(2023, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement eau", "T00188", 70000m, 1780000m, 1 },
                    { 71, 5, new DateTime(2023, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt mensuel", "T00189", 200000m, 1980000m, 0 },
                    { 72, 5, new DateTime(2023, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait guichet", "T00190", 90000m, 1890000m, 1 },
                    { 73, 5, new DateTime(2023, 5, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement téléphone", "T00191", 60000m, 1830000m, 1 },
                    { 74, 5, new DateTime(2023, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement client", "T00192", 150000m, 1980000m, 0 },
                    { 75, 5, new DateTime(2023, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait DAB", "T00193", 180000m, 1800000m, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_transactions_CompteId",
                table: "transactions",
                column: "CompteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "transactions");

            migrationBuilder.DropTable(
                name: "comptes");
        }
    }
}
