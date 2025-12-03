using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class CommentOneToOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppUSerId",
                table: "Comment",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_AppUSerId",
                table: "Comment",
                column: "AppUSerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comment_AspNetUsers_AppUSerId",
                table: "Comment",
                column: "AppUSerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comment_AspNetUsers_AppUSerId",
                table: "Comment");

            migrationBuilder.DropIndex(
                name: "IX_Comment_AppUSerId",
                table: "Comment");

            migrationBuilder.DropColumn(
                name: "AppUSerId",
                table: "Comment");
        }
    }
}
