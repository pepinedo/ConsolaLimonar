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
            migrationBuilder.Sql("DELETE FROM \"Users\";");
            migrationBuilder.Sql("DELETE FROM \"Reclamations\";");

            migrationBuilder.InsertData(
                table: "Achievements",
                columns: new[] { "Title", "Description", "Icon", "Range", "IsSecret" },
                values: new object[,]
                {
                    { "Primero de Limonar", "Servirte agua de la garrafa sin antes quitar el tapón.", "Water", null, true },
                    { "Lamida perruna", "Que Arwen te lama la cara.", "AnimalPawPrint", 4, false },
                    { "Batch cooking", "Participar en un batchcooking conjunto.", "Teaching", null , false},
                    { "Patitos", "Conseguir fotografiar los 5 patitos escondidos por toda la casa.", "ScanCamera", null, false },
                    { "Acampada", "Pasar un finde entero en la casa.", "Tent", null, false },
                    { "Borracho 1", "Beber 10 cervezas.", "Trophy", 1, false },
                    { "Borracho 2", "Beber 100 cervezas.", "Trophy", 2, false },
                    { "Borracho 3", "Beber 1000 cervezas.", "Throphy", 3, false },
                    { "Yo juego con el mío", "Traerte tu mando para jugar a algún videojuego.", "XboxController", null, false },
                    { "Medalla Cementerio", "Conseguir la Medalla Cementerio.", "Shield", null, false },
                    { "Medalla Legendarias", "Conseguir la Medalla Legendarias.", "Shield", null, false },
                    { "Cliente VIP 1", "Haber venido a esta casa 5 veces.", "PeopleStar", 1, false },
                    { "Cliente VIP 2", "Haber venido a esta casa 10 veces.", "PeopleStar", 2, false },
                    { "Cliente VIP 3", "Haber venido a esta casa 20 veces.", "PeopleStar", 3, false },
                    { "Amanecer", "Ver el amanecer en la terraza del salón.", "WeatherSunnyLow", null, false },
                    { "Melómano", "Haber escuchado todos los discos de Carlos.", "WeatherSunnyLow", 4, false },
                    { "Pintoresco", "Venir vestido de tal manera que podamos darte este logro. Si, es totalmente subjetivo.", "PersonTag", null, false },
                    { "Logro encontrado", "Crear un logro.", "AddStarburst", null, false },
                    { "Amante de lo analógico", "Elegir un vinilo y ponerlo, sin que nadie te lo diga.", "HandOpenHeart", null, true },
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM \"Achievements\";");
            migrationBuilder.Sql("DELETE FROM \"Users\";");
            migrationBuilder.Sql("DELETE FROM \"Reclamations\";");
        }
    }
}
