using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentFinder_API.Migrations
{
    /// <inheritdoc />
    public partial class changeurl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Source",
                table: "PriceHistories",
                newName: "Url");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Url",
                table: "PriceHistories",
                newName: "Source");
        }
    }
}
