using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dokkan.Api.Migrations
{
    /// <inheritdoc />
    public partial class EditVariantTableColorSizeConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Variants_ProductId_Color_Size",
                table: "Variants");

            migrationBuilder.AlterColumn<string>(
                name: "Size",
                table: "Variants",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "Variants",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateIndex(
                name: "IX_Variants_ProductId_Color_Size",
                table: "Variants",
                columns: new[] { "ProductId", "Color", "Size" },
                unique: true,
                filter: "[Color] IS NOT NULL AND [Size] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Variants_ProductId_Color_Size",
                table: "Variants");

            migrationBuilder.AlterColumn<string>(
                name: "Size",
                table: "Variants",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "Variants",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Variants_ProductId_Color_Size",
                table: "Variants",
                columns: new[] { "ProductId", "Color", "Size" },
                unique: true);
        }
    }
}
