using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BaraOferta.Service.Migrations
{
    /// <inheritdoc />
    public partial class AddMainAddressIndicator : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "MainAddress",
                table: "ShippingAddresses",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MainAddress",
                table: "ShippingAddresses");
        }
    }
}
