using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Donors.Storage.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddDictionaryGroups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Create the parent registry table and seed the four groups (deterministic ids).
            migrationBuilder.CreateTable(
                name: "dictionaries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Title = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dictionaries", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "dictionaries",
                columns: new[] { "Id", "Key", "Title" },
                values: new object[,]
                {
                    { new Guid("3111da91-68aa-57fd-a1c9-9c85d5a13c86"), "hair", "Hair color" },
                    { new Guid("699baa22-b45e-5f42-8ca6-557bf9b2c501"), "blood", "Blood type" },
                    { new Guid("a3cdf181-df3f-5c5c-b535-cd82a1b117df"), "eyes", "Eye color" },
                    { new Guid("c67c4da0-dc77-5efa-9741-739b98484c87"), "country", "Country" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_dictionaries_Key",
                table: "dictionaries",
                column: "Key",
                unique: true);

            // 2. Add the FK column to entries (nullable first so we can backfill from the old Key).
            migrationBuilder.AddColumn<Guid>(
                name: "DictionaryId",
                table: "dictionary_entries",
                type: "uuid",
                nullable: true);

            // 3. Backfill DictionaryId from the existing string Key by joining the new groups table.
            migrationBuilder.Sql(@"
                UPDATE dictionary_entries AS e
                SET ""DictionaryId"" = d.""Id""
                FROM dictionaries AS d
                WHERE d.""Key"" = e.""Key"";");

            // 4. Drop the old composite indexes that referenced the string Key.
            migrationBuilder.DropIndex(
                name: "IX_dictionary_entries_Key_Code",
                table: "dictionary_entries");

            migrationBuilder.DropIndex(
                name: "IX_dictionary_entries_Key_Value",
                table: "dictionary_entries");

            // 5. Drop the old string Key column (now superseded by the FK).
            migrationBuilder.DropColumn(
                name: "Key",
                table: "dictionary_entries");

            // 6. Now that every row is backfilled, enforce NOT NULL on the FK.
            migrationBuilder.AlterColumn<Guid>(
                name: "DictionaryId",
                table: "dictionary_entries",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            // 7. Add the new composite unique indexes and the FK constraint.
            migrationBuilder.CreateIndex(
                name: "IX_dictionary_entries_DictionaryId_Code",
                table: "dictionary_entries",
                columns: new[] { "DictionaryId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dictionary_entries_DictionaryId_Value",
                table: "dictionary_entries",
                columns: new[] { "DictionaryId", "Value" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_dictionary_entries_dictionaries_DictionaryId",
                table: "dictionary_entries",
                column: "DictionaryId",
                principalTable: "dictionaries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Reverse of Up: restore the string Key column from the FK, then drop the FK + groups.
            migrationBuilder.DropForeignKey(
                name: "FK_dictionary_entries_dictionaries_DictionaryId",
                table: "dictionary_entries");

            migrationBuilder.DropIndex(
                name: "IX_dictionary_entries_DictionaryId_Code",
                table: "dictionary_entries");

            migrationBuilder.DropIndex(
                name: "IX_dictionary_entries_DictionaryId_Value",
                table: "dictionary_entries");

            // Re-add the string Key (nullable first) and backfill from the groups table.
            migrationBuilder.AddColumn<string>(
                name: "Key",
                table: "dictionary_entries",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE dictionary_entries AS e
                SET ""Key"" = d.""Key""
                FROM dictionaries AS d
                WHERE d.""Id"" = e.""DictionaryId"";");

            migrationBuilder.AlterColumn<string>(
                name: "Key",
                table: "dictionary_entries",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32,
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "DictionaryId",
                table: "dictionary_entries");

            migrationBuilder.DropTable(
                name: "dictionaries");

            migrationBuilder.CreateIndex(
                name: "IX_dictionary_entries_Key_Code",
                table: "dictionary_entries",
                columns: new[] { "Key", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dictionary_entries_Key_Value",
                table: "dictionary_entries",
                columns: new[] { "Key", "Value" },
                unique: true);
        }
    }
}
