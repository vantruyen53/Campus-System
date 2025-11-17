using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Campus_System.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFeedBackEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Title",
                table: "Feedbacks");

            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "Feedbacks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                table: "Feedbacks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Feedbacks");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Feedbacks",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
