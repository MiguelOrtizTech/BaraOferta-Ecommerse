using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BaraOferta.Service.Migrations
{
    /// <inheritdoc />
    public partial class AddProductReviewStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "ProductReviews",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "ProductReviews");
        }
    }
}
