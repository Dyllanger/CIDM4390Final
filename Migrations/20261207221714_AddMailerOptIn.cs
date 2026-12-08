using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CIDM4390Final.Migrations
{
    /// <inheritdoc />
    public partial class AddMailerOptIn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "MailerOptIn",
                table: "Guestlist",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MailerOptIn",
                table: "Guestlist");
        }
    }
}
