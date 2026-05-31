using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Donors.Storage.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class DropDonorPhotoIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhotoIds",
                table: "donors");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<List<string>>(
                name: "PhotoIds",
                table: "donors",
                type: "text[]",
                nullable: false);
        }
    }
}
