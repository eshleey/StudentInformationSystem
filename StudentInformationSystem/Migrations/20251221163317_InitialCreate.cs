using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentInformationSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "tFakulte",
                schema: "dbo",
                columns: table => new
                {
                    fakulteID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fakulteAd = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tFakulte", x => x.fakulteID);
                    table.CheckConstraint("CK_tFakulte_fakulteAd", "LEN(LTRIM(RTRIM(fakulteAd))) > 0");
                });

            migrationBuilder.CreateTable(
                name: "tBolum",
                schema: "dbo",
                columns: table => new
                {
                    bolumID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    bolumAd = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    fakulteID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tBolum", x => x.bolumID);
                    table.CheckConstraint("CK_tBolum_bolumAd", "LEN(LTRIM(RTRIM(bolumAd))) > 0");
                    table.ForeignKey(
                        name: "FK_tBolum_tFakulte",
                        column: x => x.fakulteID,
                        principalSchema: "dbo",
                        principalTable: "tFakulte",
                        principalColumn: "fakulteID");
                });

            migrationBuilder.CreateTable(
                name: "tDers",
                schema: "dbo",
                columns: table => new
                {
                    dersID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    dersAd = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    bolumID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tDers", x => x.dersID);
                    table.CheckConstraint("CK_tDers_dersAd", "LEN(LTRIM(RTRIM(dersAd))) > 0");
                    table.ForeignKey(
                        name: "FK_tDers_tBolum",
                        column: x => x.bolumID,
                        principalSchema: "dbo",
                        principalTable: "tBolum",
                        principalColumn: "bolumID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tOgrenci",
                schema: "dbo",
                columns: table => new
                {
                    ogrenciID = table.Column<int>(type: "int", nullable: false),
                    ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    bolumID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tOgrenci", x => x.ogrenciID);
                    table.CheckConstraint("CK_tOgrenci_ad", "LEN(LTRIM(RTRIM(ad))) > 0");
                    table.CheckConstraint("CK_tOgrenci_ogrenciID", "ogrenciID > 0");
                    table.CheckConstraint("CK_tOgrenci_soyad", "LEN(LTRIM(RTRIM(soyad))) > 0");
                    table.ForeignKey(
                        name: "FK_tOgrenci_tBolum",
                        column: x => x.bolumID,
                        principalSchema: "dbo",
                        principalTable: "tBolum",
                        principalColumn: "bolumID");
                });

            migrationBuilder.CreateTable(
                name: "tOgrenciDers",
                schema: "dbo",
                columns: table => new
                {
                    ogrenciID = table.Column<int>(type: "int", nullable: false),
                    dersID = table.Column<int>(type: "int", nullable: false),
                    yil = table.Column<short>(type: "smallint", nullable: false),
                    yariyil = table.Column<byte>(type: "tinyint", nullable: false),
                    vize = table.Column<byte>(type: "tinyint", nullable: true),
                    final = table.Column<byte>(type: "tinyint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tOgrenciDers", x => new { x.ogrenciID, x.dersID, x.yil, x.yariyil });
                    table.CheckConstraint("CK_tOgrenciDers_final", "final IS NULL OR final BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_tOgrenciDers_vize", "vize IS NULL OR vize BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_tOgrenciDers_yariyil", "yariyil IN (1,2)");
                    table.CheckConstraint("CK_tOgrenciDers_yil", "yil BETWEEN 2000 AND 2100");
                    table.ForeignKey(
                        name: "FK_tOgrenciDers_tDers",
                        column: x => x.dersID,
                        principalSchema: "dbo",
                        principalTable: "tDers",
                        principalColumn: "dersID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tOgrenciDers_tOgrenci",
                        column: x => x.ogrenciID,
                        principalSchema: "dbo",
                        principalTable: "tOgrenci",
                        principalColumn: "ogrenciID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "UQ_tBolum_fakulteID_bolumAd",
                schema: "dbo",
                table: "tBolum",
                columns: new[] { "fakulteID", "bolumAd" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_tDers_bolumID_dersAd",
                schema: "dbo",
                table: "tDers",
                columns: new[] { "bolumID", "dersAd" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_tFakulte_fakulteAd",
                schema: "dbo",
                table: "tFakulte",
                column: "fakulteAd",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tOgrenci_bolumID",
                schema: "dbo",
                table: "tOgrenci",
                column: "bolumID");

            migrationBuilder.CreateIndex(
                name: "IX_tOgrenciDers_ders_yil_yariyil",
                schema: "dbo",
                table: "tOgrenciDers",
                columns: new[] { "dersID", "yil", "yariyil" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tOgrenciDers",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "tDers",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "tOgrenci",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "tBolum",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "tFakulte",
                schema: "dbo");
        }
    }
}
