using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Achievement_Seed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM \"Achievements\";");
            migrationBuilder.InsertData(
                table: "Achievements",
                columns: new[] { "Title", "Description", "Icon", "Range", "IsSecret" },
                values: new object[,]
                {
                    { "Primero de Limonar", "Servirte agua de la garrafa sin antes quitar el tapón.", "Water", null, true },
                    { "Lamida perruna", "Que Arwen te lama la cara.", "AnimalPawPrint", null, 4 },
                    { "Batch cooking", "Participar en un batchcooking conjunto.", "Teaching", null , null},
                    { "Patitos", "Conseguir fotografiar los 5 patitos escondidos por toda la casa.", "ScanCamera", null, null },
                    { "Acampada", "Pasar un finde entero en la casa.", "Tent", null, null },
                    { "Borracho 1", "Beber 10 cervezas.", "Trophy", 1, null },
                    { "Borracho 2", "Beber 100 cervezas.", "Trophy", 2, null },
                    { "Borracho 3", "Beber 1000 cervezas.", "Throphy", 3, null },
                    { "Yo juego con el mío", "Traerte tu mando para jugar a algún videojuego.", "XboxController", null, null },
                    { "Medalla Cementerio", "Conseguir la Medalla Cementerio.", "Shield", null, null },
                    { "Medalla Legendarias", "Conseguir la Medalla Legendarias.", "Shield", null, null },
                    { "Cliente VIP 1", "Haber venido a esta casa 5 veces.", "PeopleStar", 1, null },
                    { "Cliente VIP 2", "Haber venido a esta casa 10 veces.", "PeopleStar", 2, null },
                    { "Cliente VIP 3", "Haber venido a esta casa 20 veces.", "PeopleStar", 3, null },
                    { "Amanecer", "Ver el amanecer en la terraza del salón.", "WeatherSunnyLow", null, null },
                    { "Melómano", "Haber escuchado todos los discos de Carlos.", "WeatherSunnyLow", null, null },
                    { "Pintoresco", "Venir vestido de tal manera que podamos darte este logro. Si, es totalmente subjetivo.", "PersonTag", null, null },
                    { "Logro encontrado", "Crear un logro.", "AddStarburst", null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM \"Achievements\";");
        }
    }
}
