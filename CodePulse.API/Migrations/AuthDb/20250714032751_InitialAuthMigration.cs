using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodePulse.API.Migrations.AuthDb
{
    /// <inheritdoc />
    public partial class InitialAuthMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7004930a-407e-4461-974d-2840a156c102",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "ec71baf1-7e78-4f74-8d94-e3c89165ec66", "AQAAAAIAAYagAAAAEBG+Wa6IwQoSG+v3kWcx4a8ffPXoSZavdsdy4Gqb/0dYxH10csv6KbWJDuxSNLgMXw==", "0863b780-8714-413c-bad2-e3e70de7432a" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7004930a-407e-4461-974d-2840a156c102",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2028b1f1-4a42-485e-bb69-38f57da3e464", "AQAAAAIAAYagAAAAECsllpkB2iZVaSD59nHjiBNNT9p1HkvEbxrwkYN780EqJYOZCeI9vpahcatnFT5rjQ==", "48ca641c-8d1d-41f7-be1a-2750a63924c0" });
        }
    }
}
