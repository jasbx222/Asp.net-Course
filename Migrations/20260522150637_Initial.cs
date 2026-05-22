using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyApi.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "552a838d-9b0e-4271-bdd4-9993103e68c6");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d319e85d-7599-4916-b70e-f14fe53c54c0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "552a838d-9b0e-4271-bdd4-9993103e68c6", "c8aae083-7869-43e8-8e9d-c2655a9db784", "Admin", "ADMIN" },
                    { "d319e85d-7599-4916-b70e-f14fe53c54c0", "b271b29b-6189-4e9c-b78d-6be2762a5b2e", "User", "USER" }
                });
        }
    }
}
