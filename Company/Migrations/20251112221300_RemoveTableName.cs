using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Company.Migrations
{
    public partial class RemoveTableName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "51b7fcc4-73f4-4300-8bee-450a955adc62");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "da395378-cdb9-4fc7-bde4-1cf8081eb70b");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "455180f5-4955-4a58-9cdc-0a7a203af9d0", "d95083c2-3a0b-4df6-92fb-84eddcb69003", "Manager", "MANAGER" });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "5009c212-9df3-4db9-90c6-91f0e8f5c828", "02bf047c-736a-422e-910a-4aa050aca052", "Administrator", "ADMINISTRATOR" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "455180f5-4955-4a58-9cdc-0a7a203af9d0");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5009c212-9df3-4db9-90c6-91f0e8f5c828");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "51b7fcc4-73f4-4300-8bee-450a955adc62", "fa58d361-3d38-42a7-be6d-520cbea4825d", "Manager", "MANAGER" });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "da395378-cdb9-4fc7-bde4-1cf8081eb70b", "7f95c42a-708c-417f-ad9b-cbee916f5075", "Administrator", "ADMINISTRATOR" });
        }
    }
}
