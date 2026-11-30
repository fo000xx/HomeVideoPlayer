using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HomeVideoPlayer.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class AddVideoThumbnailPath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ThumbnailPath",
                table: "Videos",
                type: "TEXT",
                nullable: true
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "ThumbnailPath", table: "Videos");
        }
    }
}
