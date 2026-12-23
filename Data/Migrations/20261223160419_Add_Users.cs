using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Add_Users : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Name", "Color" },
                values: new object[,]
                {
                    { 1, "Pedro", "#FF0000" },
                    { 2, "Esther", "#00FF00" },
                    { 3, "Carlos", "#0000FF" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Name",
                keyValues: new object[] { "Pedro", "Esther", "Carlos" });
        }
    }
}
