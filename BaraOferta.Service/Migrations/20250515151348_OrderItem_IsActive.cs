using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BaraOferta.Service.Migrations
{
    /// <inheritdoc />
    public partial class OrderItem_IsActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "OrderItems",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "OrderItems");
        }
    }
}
