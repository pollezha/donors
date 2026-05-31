using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Donors.Storage.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddDictionaryUuidIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_dictionary_entries",
                table: "dictionary_entries");

            migrationBuilder.DropIndex(
                name: "IX_dictionary_entries_Key",
                table: "dictionary_entries");

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "blood", "A(1)-" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "blood", "A(1)+" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "blood", "A(2)-" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "blood", "A(2)+" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "blood", "AB(4)-" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "blood", "AB(4)+" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "blood", "B(3)-" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "blood", "B(3)+" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Afghanistan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Albania" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Algeria" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Andorra" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Angola" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Antigua & Barbuda" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Argentina" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Armenia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Australia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Austria" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Azerbaijan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Bahamas" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Bahrain" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Bangladesh" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Barbados" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Belarus" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Belgium" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Belize" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Benin" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Bhutan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Bolivia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Bosnia & Herzegovina" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Botswana" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Brazil" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Brunei" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Bulgaria" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Burkina Faso" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Burundi" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Cabo Verde" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Cambodia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Cameroon" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Canada" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Central African Republic" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Chad" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Chile" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "China" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Colombia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Comoros" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Congo" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Congo (DRC)" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Costa Rica" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Croatia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Cuba" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Cyprus" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Czechia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Denmark" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Djibouti" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Dominica" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Dominican Republic" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Ecuador" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Egypt" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "El Salvador" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Equatorial Guinea" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Eritrea" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Estonia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Eswatini" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Ethiopia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Fiji" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Finland" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "France" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Gabon" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Gambia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Georgia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Germany" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Ghana" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Greece" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Grenada" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Guatemala" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Guinea" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Guinea-Bissau" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Guyana" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Haiti" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Honduras" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Hungary" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Iceland" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "India" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Indonesia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Iran" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Iraq" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Ireland" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Israel" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Italy" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Jamaica" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Japan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Jordan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Kazakhstan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Kenya" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Kiribati" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Kuwait" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Kyrgyzstan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Laos" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Latvia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Lebanon" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Lesotho" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Liberia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Libya" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Liechtenstein" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Lithuania" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Luxembourg" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Madagascar" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Malawi" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Malaysia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Maldives" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Mali" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Malta" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Marshall Islands" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Mauritania" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Mauritius" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Mexico" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Micronesia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Moldova" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Monaco" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Mongolia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Montenegro" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Morocco" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Mozambique" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Myanmar" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Namibia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Nauru" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Nepal" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Netherlands" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "New Zealand" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Nicaragua" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Niger" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Nigeria" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Norway" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Oman" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Pakistan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Palau" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Panama" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Papua New Guinea" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Paraguay" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Peru" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Philippines" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Poland" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Portugal" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Qatar" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Romania" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Russia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Rwanda" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Samoa" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "San Marino" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "São Tomé & Príncipe" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Saudi Arabia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Senegal" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Serbia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Seychelles" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Sierra Leone" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Singapore" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Slovakia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Slovenia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Solomon Islands" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Somalia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "South Africa" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "South Sudan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Spain" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Sri Lanka" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "St. Kitts & Nevis" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "St. Lucia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "St. Vincent & Grenadines" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Sudan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Suriname" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Sweden" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Switzerland" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Syria" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Taiwan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Tajikistan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Tanzania" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Thailand" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Timor-Leste" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Togo" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Tonga" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Trinidad & Tobago" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Tunisia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Turkey" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Turkmenistan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Tuvalu" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Uganda" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Ukraine" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "United Arab Emirates" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "United Kingdom" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "United States" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Uruguay" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Uzbekistan" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Vanuatu" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Venezuela" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Vietnam" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Yemen" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Zambia" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "country", "Zimbabwe" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "eyes", "Amber" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "eyes", "Black" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "eyes", "Blue" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "eyes", "Brown" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "eyes", "Green" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "eyes", "Grey" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "eyes", "Hazel" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "hair", "Auburn" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "hair", "Bald" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "hair", "Black" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "hair", "Blonde" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "hair", "Brown" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "hair", "Brunette" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "hair", "Chestnut" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "hair", "Grey" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "hair", "Red" });

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumns: new[] { "Key", "Value" },
                keyValues: new object[] { "hair", "White" });

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "dictionary_entries",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(8)",
                oldMaxLength: 8,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "dictionary_entries",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_dictionary_entries",
                table: "dictionary_entries",
                column: "Id");

            migrationBuilder.InsertData(
                table: "dictionary_entries",
                columns: new[] { "Id", "Code", "Key", "SortOrder", "Value" },
                values: new object[,]
                {
                    { new Guid("019042cb-1327-5d99-88a8-ed12903998c7"), "GQ", "country", 52, "Equatorial Guinea" },
                    { new Guid("0245ec19-fe24-59e4-a21e-c10f3e0d8755"), "AF", "country", 0, "Afghanistan" },
                    { new Guid("0297bb89-2d60-5b3c-92a4-b7d4b1f3614c"), "VE", "country", 185, "Venezuela" },
                    { new Guid("04e5352e-b451-5079-bf04-728feb9f11b0"), "SA", "country", 146, "Saudi Arabia" },
                    { new Guid("05a2ff3b-0a3c-5ff9-ae6a-34cbf4aa1fdb"), "UG", "country", 177, "Uganda" },
                    { new Guid("05f5cabe-06c7-5bf4-84e5-232ffea7b8a3"), "PA", "country", 129, "Panama" },
                    { new Guid("09397218-7eed-5e58-acf9-7293ad8c252a"), "chestnut", "hair", 6, "Chestnut" },
                    { new Guid("0a805022-2f32-5cd8-babf-9e85ac836054"), "OM", "country", 126, "Oman" },
                    { new Guid("0b7d6680-eb15-5d16-acf1-df861975f097"), "CR", "country", 40, "Costa Rica" },
                    { new Guid("0de9654b-d2c7-525c-b023-1faa504f722d"), "TH", "country", 168, "Thailand" },
                    { new Guid("0e7829dd-28fd-5ead-9757-daba8d47eebd"), "MU", "country", 107, "Mauritius" },
                    { new Guid("0fe65d6f-78d5-5271-ac27-7aeb2b416602"), "brunette", "hair", 3, "Brunette" },
                    { new Guid("102c4d17-af5a-5a88-850b-18a57e893849"), "bald", "hair", 9, "Bald" },
                    { new Guid("10f2f27c-10bf-5162-a659-ae6b998524af"), "RU", "country", 138, "Russia" },
                    { new Guid("14077c45-bb3f-5fd9-b22e-f347692984b4"), "CM", "country", 30, "Cameroon" },
                    { new Guid("170b4409-afd5-502f-83c0-59170760e412"), "JO", "country", 84, "Jordan" },
                    { new Guid("1895dcb0-2f76-55b9-be91-7708d57e0b77"), "ME", "country", 113, "Montenegro" },
                    { new Guid("18c163de-0ce2-5286-9cfe-854716868fd4"), "YE", "country", 187, "Yemen" },
                    { new Guid("1b3a1b6b-a58a-5cb2-82d2-55a35701d803"), "JM", "country", 82, "Jamaica" },
                    { new Guid("1f97b4f2-6fca-5b73-aa85-5048a55b6f76"), "KZ", "country", 85, "Kazakhstan" },
                    { new Guid("2184ce16-4c56-5515-a50a-81b8a060e538"), "ab4-minus", "blood", 7, "AB(4)-" },
                    { new Guid("220bdcd3-968e-58cf-8f2b-5e52f2bafb00"), "LU", "country", 98, "Luxembourg" },
                    { new Guid("22c4ae1d-6770-5d56-9f13-bc207a73dbdf"), "KH", "country", 29, "Cambodia" },
                    { new Guid("24cda084-55af-5467-b3e9-79f2337b12df"), "SS", "country", 157, "South Sudan" },
                    { new Guid("26e388c3-3b3c-5546-bd62-7962df0235b9"), "GN", "country", 68, "Guinea" },
                    { new Guid("289484cd-e843-5841-8a9b-67d9f216533d"), "TO", "country", 171, "Tonga" },
                    { new Guid("301b2681-c323-5ec6-b5df-c934a2a9d9ab"), "TW", "country", 165, "Taiwan" },
                    { new Guid("321f76d1-38e8-5874-8447-9464eac29c06"), "SO", "country", 155, "Somalia" },
                    { new Guid("342ea40d-0d93-56d3-897c-fd57e9903812"), "LI", "country", 96, "Liechtenstein" },
                    { new Guid("351aeebf-4acf-55ad-90a9-56b96afba6b8"), "MM", "country", 116, "Myanmar" },
                    { new Guid("356e61a1-9833-5b0a-a0c5-bc85ab1cd989"), "b3-minus", "blood", 6, "B(3)-" },
                    { new Guid("3634e3e2-c199-59aa-b5f1-9d0ee15ac093"), "CU", "country", 42, "Cuba" },
                    { new Guid("365b2e15-76e5-5dd5-8445-8df931c76220"), "HR", "country", 41, "Croatia" },
                    { new Guid("379b99f1-254e-559e-89f7-69f4c76e52e5"), "DK", "country", 45, "Denmark" },
                    { new Guid("38d794d4-f9f6-5a57-8af2-60ea29b49fbd"), "DE", "country", 63, "Germany" },
                    { new Guid("39ccce05-2d26-51f9-9491-5d2bb1542608"), "TJ", "country", 166, "Tajikistan" },
                    { new Guid("39d315f5-54e5-57f2-a310-1094c5c6d401"), "CD", "country", 39, "Congo (DRC)" },
                    { new Guid("3e1dabe2-36fe-5115-bffa-c751e1665eb9"), "TN", "country", 173, "Tunisia" },
                    { new Guid("3e9bfcf4-6b14-52e3-89dc-35664e764890"), "CG", "country", 38, "Congo" },
                    { new Guid("4040f307-b643-58f4-b935-32ed45849051"), "LR", "country", 94, "Liberia" },
                    { new Guid("40c6a8fc-446a-5cff-8f46-5734d46fa21d"), "LK", "country", 159, "Sri Lanka" },
                    { new Guid("4406cc1e-ad5c-5892-b8e8-050e28570c0d"), "AR", "country", 6, "Argentina" },
                    { new Guid("488d78fb-78e5-5fdd-b06e-abafdfe310d9"), "US", "country", 181, "United States" },
                    { new Guid("49df4f86-4aad-52f5-bb94-1773e02724db"), "IQ", "country", 78, "Iraq" },
                    { new Guid("49ee1dba-703a-5dd1-a5f0-35d2502ed1bf"), "amber", "eyes", 0, "Amber" },
                    { new Guid("4bddade3-3ea1-5a25-8eb6-13e8d28ea947"), "UZ", "country", 183, "Uzbekistan" },
                    { new Guid("4c116c95-bdd3-575e-a46d-570651456d60"), "VU", "country", 184, "Vanuatu" },
                    { new Guid("4d833b0f-f78d-59c2-b06f-897bfdb951ea"), "NA", "country", 117, "Namibia" },
                    { new Guid("4dcc7a3c-b764-5558-8937-99e8e8e1ab91"), "MV", "country", 102, "Maldives" },
                    { new Guid("4e6fe237-e136-5ac6-9ea9-63008cdaf9e1"), "LA", "country", 90, "Laos" },
                    { new Guid("500b01b8-be99-5a71-a515-da78e43d7567"), "AZ", "country", 10, "Azerbaijan" },
                    { new Guid("51bc2c3a-44fe-539b-93ad-dab658702e82"), "DM", "country", 47, "Dominica" },
                    { new Guid("51d76133-7f87-54fc-be65-6362967e77bb"), "a1-minus", "blood", 4, "A(1)-" },
                    { new Guid("52f5657c-50cc-52e9-be04-ac63c19056f7"), "IN", "country", 75, "India" },
                    { new Guid("5302d6a7-151b-5f16-bc4e-4b4bec50af3d"), "MC", "country", 111, "Monaco" },
                    { new Guid("550497d0-e506-5700-8b16-5eb1c913f04b"), "DO", "country", 48, "Dominican Republic" },
                    { new Guid("558ce65c-849e-56d4-81ea-3f7f07600ef0"), "AG", "country", 5, "Antigua & Barbuda" },
                    { new Guid("5684d89e-2cd2-5f20-8b2e-342aff2a2ce0"), "BT", "country", 19, "Bhutan" },
                    { new Guid("56b3c5eb-fdbd-5877-8182-a655d8e38606"), "MZ", "country", 115, "Mozambique" },
                    { new Guid("59285ea7-c661-5815-8c8a-5a0885cc68b5"), "FI", "country", 58, "Finland" },
                    { new Guid("59ba348c-a89c-5a32-aa57-2addd6a8b673"), "IL", "country", 80, "Israel" },
                    { new Guid("5b04a841-c0d0-57e5-8c1e-420a1b090a01"), "ZW", "country", 189, "Zimbabwe" },
                    { new Guid("5be45ad2-4da2-5231-9757-9c4a6890308c"), "NE", "country", 123, "Niger" },
                    { new Guid("5c08709e-5487-5e9a-b846-f19c2c898a42"), "LT", "country", 97, "Lithuania" },
                    { new Guid("5d6cc32c-4594-51c2-8b0f-bc20d6d3adf9"), "VC", "country", 142, "St. Vincent & Grenadines" },
                    { new Guid("5f3dbadd-80a8-5ad3-bbae-4cf7cc0a87f9"), "MW", "country", 100, "Malawi" },
                    { new Guid("61073c6b-016a-5f43-aa63-3486dce4b2ad"), "ST", "country", 145, "São Tomé & Príncipe" },
                    { new Guid("61ef7419-7e78-55a7-bcce-e5292946272d"), "BZ", "country", 17, "Belize" },
                    { new Guid("634e6ee1-a313-50bd-bb95-8e8e2ad7fd8b"), "ID", "country", 76, "Indonesia" },
                    { new Guid("6461d841-af95-5253-995c-9f70512ef268"), "SL", "country", 150, "Sierra Leone" },
                    { new Guid("64709ed0-8f48-54b9-83cc-93a92b8e7c54"), "MH", "country", 105, "Marshall Islands" },
                    { new Guid("657ea6b6-bd5a-5e4b-8faf-781bd5fe5d4a"), "QA", "country", 136, "Qatar" },
                    { new Guid("6629cf59-4867-5aad-8220-682fa511e416"), "TV", "country", 176, "Tuvalu" },
                    { new Guid("664317a1-9d17-5908-a9b0-223de6a79542"), "LC", "country", 141, "St. Lucia" },
                    { new Guid("66c17121-762c-56c5-9e45-495d9be09ed2"), "AT", "country", 9, "Austria" },
                    { new Guid("680bee40-c56a-5dd6-b393-9668190bed9a"), "EG", "country", 50, "Egypt" },
                    { new Guid("682ead77-c44f-5ad6-b816-b59332a0ef7b"), "EE", "country", 54, "Estonia" },
                    { new Guid("683f56b0-0f32-5782-878d-71fe308d404d"), "hazel", "eyes", 5, "Hazel" },
                    { new Guid("68b60079-7c80-56aa-ac20-582b0c612444"), "white", "hair", 8, "White" },
                    { new Guid("69fba41c-1e2a-5f0f-a2fa-4b7500fb9955"), "BO", "country", 20, "Bolivia" },
                    { new Guid("6a371a08-996b-52d4-bccb-207d824e544f"), "AD", "country", 3, "Andorra" },
                    { new Guid("6b077b8c-19dd-5cfe-b1e4-9feac81b1bf6"), "IR", "country", 77, "Iran" },
                    { new Guid("6b492ca4-ba9a-52ce-816d-ba48adba67f8"), "CY", "country", 43, "Cyprus" },
                    { new Guid("6b5f548f-95ce-5e75-9549-55116f59d6be"), "PY", "country", 131, "Paraguay" },
                    { new Guid("6b8e11e3-f9f5-5b7d-b1eb-b16d2821ceb2"), "BN", "country", 24, "Brunei" },
                    { new Guid("6c7b4ad2-84d1-53a5-af0b-a57bab799910"), "CF", "country", 32, "Central African Republic" },
                    { new Guid("6e22453b-e2ed-5853-b48d-62a0b4c5cd03"), "LV", "country", 91, "Latvia" },
                    { new Guid("70d7bac9-bde4-54d0-8656-94d70ec02ee9"), "MR", "country", 106, "Mauritania" },
                    { new Guid("716d2f88-5098-5f65-80cb-688c009ad4b4"), "KW", "country", 88, "Kuwait" },
                    { new Guid("73a12f77-22d6-5504-a1df-82a06a33d933"), "IT", "country", 81, "Italy" },
                    { new Guid("73e210ce-6254-5e2a-9211-105a82a5849a"), "LY", "country", 95, "Libya" },
                    { new Guid("75027d69-6175-5391-9b1b-12f7d7579d1c"), "NZ", "country", 121, "New Zealand" },
                    { new Guid("76acd190-5300-54f7-ac4c-2da30c6e7d6a"), "a2-plus", "blood", 1, "A(2)+" },
                    { new Guid("79614420-7641-592e-bdaf-1cd1873ef4cf"), "blue", "eyes", 1, "Blue" },
                    { new Guid("7ba7d01f-37d5-5b7c-9ce3-8e0800e4a8f3"), "PG", "country", 130, "Papua New Guinea" },
                    { new Guid("7bb52d7f-7c4b-56ed-8193-e9adde418bbe"), "SC", "country", 149, "Seychelles" },
                    { new Guid("7bd3cf81-05c2-5abe-8b37-6b64ad45b34e"), "RO", "country", 137, "Romania" },
                    { new Guid("7dc8d3b0-9fe7-5d20-a688-53a61dab5975"), "SM", "country", 144, "San Marino" },
                    { new Guid("7dd9ed11-d952-50d7-85b3-8ce5538115c4"), "BS", "country", 11, "Bahamas" },
                    { new Guid("7dffedb1-6885-5999-a4b3-6655907896cf"), "BA", "country", 21, "Bosnia & Herzegovina" },
                    { new Guid("80b0c859-1fa8-5f03-bed5-b52e41d2ab17"), "TM", "country", 175, "Turkmenistan" },
                    { new Guid("8150aadb-afdb-54a8-a24b-41bcd257564e"), "SR", "country", 161, "Suriname" },
                    { new Guid("821caba7-92c3-5d1a-b491-95ff57aed260"), "GE", "country", 62, "Georgia" },
                    { new Guid("82533942-7631-5a3e-8c5f-483b5cc595aa"), "CL", "country", 34, "Chile" },
                    { new Guid("841e1fb1-2451-5721-a03b-fac05155ae43"), "SK", "country", 152, "Slovakia" },
                    { new Guid("84949394-ca92-5e93-a6ef-34c0aa7127d9"), "VN", "country", 186, "Vietnam" },
                    { new Guid("85b88b7c-0621-54bd-a30c-289269d5057d"), "DZ", "country", 2, "Algeria" },
                    { new Guid("861c4c12-25d1-5828-bcdc-28f73c54fe6d"), "TG", "country", 170, "Togo" },
                    { new Guid("89c25bfe-568b-5ed2-8dd8-8188e036ab87"), "KN", "country", 140, "St. Kitts & Nevis" },
                    { new Guid("8bb201a1-861c-510e-8775-28fd1862765c"), "blonde", "hair", 1, "Blonde" },
                    { new Guid("8bdc876e-7bd5-5af2-928a-abd4eed57b74"), "WS", "country", 143, "Samoa" },
                    { new Guid("8df0335d-6a7e-57fa-8d68-98dcf01c9acb"), "TT", "country", 172, "Trinidad & Tobago" },
                    { new Guid("903f4b8b-7115-5749-b7fa-999eccacbd65"), "MT", "country", 104, "Malta" },
                    { new Guid("91c01bf4-0dd6-56ab-b48f-8235a6e4e0c4"), "GA", "country", 60, "Gabon" },
                    { new Guid("91ef520b-8075-5e65-ad0f-03a1de96e133"), "GT", "country", 67, "Guatemala" },
                    { new Guid("93613e0a-10f7-5031-b903-1ab30aea6cc8"), "SI", "country", 153, "Slovenia" },
                    { new Guid("93a307ca-f100-52d9-9ce4-3ee803921077"), "NL", "country", 120, "Netherlands" },
                    { new Guid("95e5e01e-bc7e-5946-91d4-c3c758bb3942"), "PT", "country", 135, "Portugal" },
                    { new Guid("96da4c9c-2fac-5931-9f28-e1a9ff715059"), "ab4-plus", "blood", 3, "AB(4)+" },
                    { new Guid("9914aa23-6a2a-5483-b8f9-2700eeed877e"), "IS", "country", 74, "Iceland" },
                    { new Guid("9a7720a6-4381-5000-8e41-f2e8331f910b"), "BJ", "country", 18, "Benin" },
                    { new Guid("9af8865d-3bf9-58e0-bdad-64c2322e291e"), "grey", "hair", 7, "Grey" },
                    { new Guid("9bd94cd2-74d2-562f-b600-e03d9ee8de7d"), "ES", "country", 158, "Spain" },
                    { new Guid("9be8c923-be9a-548d-96e0-636d25000db2"), "BD", "country", 13, "Bangladesh" },
                    { new Guid("9c5bafb4-df81-52d4-a773-20ee9ac7df61"), "IE", "country", 79, "Ireland" },
                    { new Guid("9e53e531-af77-54c4-bbe9-0a679493931d"), "KG", "country", 89, "Kyrgyzstan" },
                    { new Guid("9f308f8c-1464-5a39-aef7-09c99c9df57f"), "AE", "country", 179, "United Arab Emirates" },
                    { new Guid("9fe8a14a-478a-5c1b-ac8c-8a41f6ec6755"), "MN", "country", 112, "Mongolia" },
                    { new Guid("a0113795-98ed-5a31-ad79-ff4c11a77ad6"), "ML", "country", 103, "Mali" },
                    { new Guid("a177c8d5-98a4-5bbc-a905-388b1f4f1a85"), "NP", "country", 119, "Nepal" },
                    { new Guid("a198c4f2-cfcb-5329-999f-5b820c996d9f"), "auburn", "hair", 4, "Auburn" },
                    { new Guid("a24c2737-2a2c-5b22-aeee-deace784c3a6"), "brown", "hair", 2, "Brown" },
                    { new Guid("a25cff38-c41e-556c-8a84-d6a5b299a2f8"), "ZM", "country", 188, "Zambia" },
                    { new Guid("a2dd830b-8c07-57e5-b6b9-b1ee6f61b8f3"), "CA", "country", 31, "Canada" },
                    { new Guid("a68e3328-0b27-5f8a-80c3-388386b1e433"), "JP", "country", 83, "Japan" },
                    { new Guid("a8369e72-9bb7-5b9b-a0c8-36fc31849432"), "HU", "country", 73, "Hungary" },
                    { new Guid("a98298fd-a56e-5f61-854a-6f97f9b1f5bc"), "HT", "country", 71, "Haiti" },
                    { new Guid("aa71a230-2290-591e-a5b2-b55c97b0b624"), "MX", "country", 108, "Mexico" },
                    { new Guid("aead14f0-4bd2-5aa9-afcb-95071507c509"), "GD", "country", 66, "Grenada" },
                    { new Guid("b03ca1b4-8639-596d-a74b-fda4d68c571e"), "a1-plus", "blood", 0, "A(1)+" },
                    { new Guid("b0e67381-a893-5ad0-a276-4464a0034b6e"), "grey", "eyes", 4, "Grey" },
                    { new Guid("b3d12789-8f2b-5640-b7be-8e67c22ddf6d"), "green", "eyes", 3, "Green" },
                    { new Guid("b3ed23e9-1ca5-5f88-abfb-574587d442d5"), "EC", "country", 49, "Ecuador" },
                    { new Guid("b43e1710-83db-5d22-8b4e-1d73daca02c9"), "NI", "country", 122, "Nicaragua" },
                    { new Guid("b5d84e90-5148-55e8-ae7c-629e21fc5ae5"), "ET", "country", 56, "Ethiopia" },
                    { new Guid("b6a4966d-1de4-5d76-9cf1-a3f68209e427"), "ER", "country", 53, "Eritrea" },
                    { new Guid("b7197d82-9020-5a89-8b7d-c741e5deab02"), "black", "hair", 0, "Black" },
                    { new Guid("b7d63f23-116e-5e65-b051-2751f32e500e"), "LB", "country", 92, "Lebanon" },
                    { new Guid("b8c95f9c-f173-5ce5-8907-a7a03f67597b"), "MA", "country", 114, "Morocco" },
                    { new Guid("b9c68401-2fce-5106-b6f5-edc259228e7d"), "GM", "country", 61, "Gambia" },
                    { new Guid("bacd00d0-8449-5ae7-89e2-902a7f87494f"), "RS", "country", 148, "Serbia" },
                    { new Guid("bae8877a-94da-5d6a-8dde-4286b4138257"), "KI", "country", 87, "Kiribati" },
                    { new Guid("be51a2af-4852-5c6a-8f62-f2dc2f466ea8"), "SZ", "country", 55, "Eswatini" },
                    { new Guid("bef27845-def0-5a47-9f84-c61e93aed741"), "BW", "country", 22, "Botswana" },
                    { new Guid("bf805c43-c1b1-5f6e-99b5-cb034af33a35"), "PW", "country", 128, "Palau" },
                    { new Guid("bff9a79e-4fa2-5e78-b1f0-9b4cc964ccd8"), "TZ", "country", 167, "Tanzania" },
                    { new Guid("c16a7ee4-9345-5f10-9064-0ef2f5564470"), "TR", "country", 174, "Turkey" },
                    { new Guid("c2007c8e-9cbb-5e8a-961f-9a89abceda87"), "b3-plus", "blood", 2, "B(3)+" },
                    { new Guid("c2f96f54-4621-5753-830c-19034aca4eaf"), "GH", "country", 64, "Ghana" },
                    { new Guid("c31bcb33-e576-5b49-aa2d-6ea95e6a4bb4"), "SE", "country", 162, "Sweden" },
                    { new Guid("c42e6328-6c36-5c23-b6b1-233ebb83b3ea"), "UY", "country", 182, "Uruguay" },
                    { new Guid("c6e55a9c-eb5c-5089-afcd-ccedd3ffac47"), "AO", "country", 4, "Angola" },
                    { new Guid("c859c3a8-0ef8-54a3-9bd5-25bc99d3f8fb"), "GW", "country", 69, "Guinea-Bissau" },
                    { new Guid("c8c1d1bc-cf5e-5cce-b2b3-90f154c2d45d"), "CN", "country", 35, "China" },
                    { new Guid("c9e3898b-7baa-5c99-8f97-47168d15b0cb"), "NG", "country", 124, "Nigeria" },
                    { new Guid("ca78858c-f566-59f4-8e35-b5e34f1e257f"), "FM", "country", 109, "Micronesia" },
                    { new Guid("cb9be555-c9a7-5905-a0de-73f9b307c7f4"), "NO", "country", 125, "Norway" },
                    { new Guid("cbd9aaa6-aa5e-5a24-8354-08f2649d9963"), "KM", "country", 37, "Comoros" },
                    { new Guid("cc776d81-0743-57bc-a35d-5116aa6286a9"), "MY", "country", 101, "Malaysia" },
                    { new Guid("ccb2bfc7-64a0-599e-99f8-d7440a4fc287"), "BI", "country", 27, "Burundi" },
                    { new Guid("cd1aa48a-240c-5d86-b54e-0e8a01f8234d"), "BB", "country", 14, "Barbados" },
                    { new Guid("d1ccb3b3-3be3-59e3-92e3-7c958a2142d1"), "BG", "country", 25, "Bulgaria" },
                    { new Guid("d2947524-4ccd-5eae-8186-4b16fc823aca"), "CV", "country", 28, "Cabo Verde" },
                    { new Guid("d367c318-19ed-59b1-b901-1d54eb985d14"), "ZA", "country", 156, "South Africa" },
                    { new Guid("d4f44945-6c29-52ba-bdb1-7c358640c94d"), "BY", "country", 15, "Belarus" },
                    { new Guid("d500c619-a1dc-5965-b6a7-7934c21bf72e"), "MD", "country", 110, "Moldova" },
                    { new Guid("d506d1db-eb0c-57d0-96f8-bec8536ef239"), "brown", "eyes", 2, "Brown" },
                    { new Guid("d6687031-14b6-5a07-88a4-aded2ed4c454"), "RW", "country", 139, "Rwanda" },
                    { new Guid("d6e8ab11-7146-58d7-aa6b-e877c46536fc"), "BE", "country", 16, "Belgium" },
                    { new Guid("d79490c4-13f7-5694-940f-51894a7e93c5"), "PE", "country", 132, "Peru" },
                    { new Guid("d8227fb0-af5e-5bf5-beba-0f184ae7d980"), "SN", "country", 147, "Senegal" },
                    { new Guid("d82ac924-ef28-5095-994b-7b104926e818"), "SG", "country", 151, "Singapore" },
                    { new Guid("d95d890e-d467-5370-b2a9-76a925fe76e4"), "DJ", "country", 46, "Djibouti" },
                    { new Guid("da4a8d46-1df1-57b1-85ff-959ddf6f1075"), "SY", "country", 164, "Syria" },
                    { new Guid("da7d19eb-d462-55cc-bd0d-79da15758943"), "TL", "country", 169, "Timor-Leste" },
                    { new Guid("dacd87c0-10de-5b6a-bd14-36306a7b2316"), "CH", "country", 163, "Switzerland" },
                    { new Guid("db05514b-0bb3-596d-a4fb-23eca62825af"), "UA", "country", 178, "Ukraine" },
                    { new Guid("db779486-71bb-5c12-a08a-fe9b68de8c8f"), "GB", "country", 180, "United Kingdom" },
                    { new Guid("df54d654-7c8b-5381-af2e-c08cd73a6ddf"), "GY", "country", 70, "Guyana" },
                    { new Guid("dfd3f74d-4ef9-5ac9-a538-a8e4795aa80c"), "a2-minus", "blood", 5, "A(2)-" },
                    { new Guid("e0814619-fed2-569b-a654-24814353779c"), "AL", "country", 1, "Albania" },
                    { new Guid("e13585e2-baf7-535c-9c5e-b6b07ad5f41f"), "MG", "country", 99, "Madagascar" },
                    { new Guid("e279a198-7592-5fb7-a1af-a44f3abd0891"), "CZ", "country", 44, "Czechia" },
                    { new Guid("e2ab88d8-ed71-532d-9d36-eaf3f1184c69"), "KE", "country", 86, "Kenya" },
                    { new Guid("e2d3623c-a056-522c-81b0-2421c35cad64"), "red", "hair", 5, "Red" },
                    { new Guid("e4a25682-cde6-5c17-883b-13110a3d61b4"), "PH", "country", 133, "Philippines" },
                    { new Guid("e5d9c1d8-2ffa-5b70-885c-5024eed36659"), "black", "eyes", 6, "Black" },
                    { new Guid("e68e11c5-9054-52bf-9220-31ecd09d9b09"), "FJ", "country", 57, "Fiji" },
                    { new Guid("e7a98ccf-1dd7-5039-a91a-d9a385980175"), "TD", "country", 33, "Chad" },
                    { new Guid("eac21aaa-cbd8-5a50-b644-59b658ec6a42"), "BF", "country", 26, "Burkina Faso" },
                    { new Guid("ec32c114-c56e-5d74-9245-233d879cf181"), "NR", "country", 118, "Nauru" },
                    { new Guid("ec57dbb3-7fa0-5511-8a4e-ec4b9ae85e4f"), "AM", "country", 7, "Armenia" },
                    { new Guid("ee4273aa-3a1f-5546-931c-e5ddf83ed2e6"), "SV", "country", 51, "El Salvador" },
                    { new Guid("eea11fc7-1266-585b-a20c-a7d8be645eb2"), "LS", "country", 93, "Lesotho" },
                    { new Guid("f034ec36-6caf-538d-a757-7133b2d00575"), "FR", "country", 59, "France" },
                    { new Guid("f253c8ba-fb0d-59d9-9fd3-cc12bef70474"), "CO", "country", 36, "Colombia" },
                    { new Guid("f2785866-ee25-5800-a2b3-c46b1f2a3b36"), "BR", "country", 23, "Brazil" },
                    { new Guid("f69d3652-5050-5b49-a700-e4677cd6af2d"), "BH", "country", 12, "Bahrain" },
                    { new Guid("f703d894-3a64-5e2e-b389-1cb99de6f756"), "PK", "country", 127, "Pakistan" },
                    { new Guid("f70c5c99-dafd-5b0b-9b7d-36412e027fb2"), "HN", "country", 72, "Honduras" },
                    { new Guid("f76e5e0a-3540-5e76-8996-ac5d9858913c"), "PL", "country", 134, "Poland" },
                    { new Guid("f7b2cb23-3933-5621-9b68-e84579cc4e92"), "GR", "country", 65, "Greece" },
                    { new Guid("fa53b05e-7f91-556e-b65a-079215ad46a3"), "SD", "country", 160, "Sudan" },
                    { new Guid("faf820e1-3e00-51af-aa55-c641ff4985e4"), "AU", "country", 8, "Australia" },
                    { new Guid("fd012e02-7f12-552c-83cf-0ca38d04f4f4"), "SB", "country", 154, "Solomon Islands" }
                });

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

            // Backfill donor references: convert literal values to dictionary entry UUIDs.
            // Rows whose value doesn't match any entry are left as-is (acceptable).
            migrationBuilder.Sql(@"
                UPDATE donors SET ""Eyes""     = de.""Id""::text FROM dictionary_entries de WHERE de.""Key"" = 'eyes'    AND de.""Value"" = donors.""Eyes"";
                UPDATE donors SET ""Hair""     = de.""Id""::text FROM dictionary_entries de WHERE de.""Key"" = 'hair'    AND de.""Value"" = donors.""Hair"";
                UPDATE donors SET ""Blood""    = de.""Id""::text FROM dictionary_entries de WHERE de.""Key"" = 'blood'   AND de.""Value"" = donors.""Blood"";
                UPDATE donors SET ""Passport"" = de.""Id""::text FROM dictionary_entries de WHERE de.""Key"" = 'country' AND de.""Value"" = donors.""Passport"";
                UPDATE donors SET ""Location"" = de.""Id""::text FROM dictionary_entries de WHERE de.""Key"" = 'country' AND de.""Value"" = donors.""Location"";
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_dictionary_entries",
                table: "dictionary_entries");

            migrationBuilder.DropIndex(
                name: "IX_dictionary_entries_Key_Code",
                table: "dictionary_entries");

            migrationBuilder.DropIndex(
                name: "IX_dictionary_entries_Key_Value",
                table: "dictionary_entries");

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("019042cb-1327-5d99-88a8-ed12903998c7"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("0245ec19-fe24-59e4-a21e-c10f3e0d8755"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("0297bb89-2d60-5b3c-92a4-b7d4b1f3614c"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("04e5352e-b451-5079-bf04-728feb9f11b0"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("05a2ff3b-0a3c-5ff9-ae6a-34cbf4aa1fdb"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("05f5cabe-06c7-5bf4-84e5-232ffea7b8a3"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("09397218-7eed-5e58-acf9-7293ad8c252a"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("0a805022-2f32-5cd8-babf-9e85ac836054"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("0b7d6680-eb15-5d16-acf1-df861975f097"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("0de9654b-d2c7-525c-b023-1faa504f722d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("0e7829dd-28fd-5ead-9757-daba8d47eebd"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("0fe65d6f-78d5-5271-ac27-7aeb2b416602"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("102c4d17-af5a-5a88-850b-18a57e893849"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("10f2f27c-10bf-5162-a659-ae6b998524af"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("14077c45-bb3f-5fd9-b22e-f347692984b4"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("170b4409-afd5-502f-83c0-59170760e412"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("1895dcb0-2f76-55b9-be91-7708d57e0b77"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("18c163de-0ce2-5286-9cfe-854716868fd4"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("1b3a1b6b-a58a-5cb2-82d2-55a35701d803"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("1f97b4f2-6fca-5b73-aa85-5048a55b6f76"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("2184ce16-4c56-5515-a50a-81b8a060e538"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("220bdcd3-968e-58cf-8f2b-5e52f2bafb00"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("22c4ae1d-6770-5d56-9f13-bc207a73dbdf"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("24cda084-55af-5467-b3e9-79f2337b12df"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("26e388c3-3b3c-5546-bd62-7962df0235b9"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("289484cd-e843-5841-8a9b-67d9f216533d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("301b2681-c323-5ec6-b5df-c934a2a9d9ab"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("321f76d1-38e8-5874-8447-9464eac29c06"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("342ea40d-0d93-56d3-897c-fd57e9903812"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("351aeebf-4acf-55ad-90a9-56b96afba6b8"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("356e61a1-9833-5b0a-a0c5-bc85ab1cd989"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("3634e3e2-c199-59aa-b5f1-9d0ee15ac093"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("365b2e15-76e5-5dd5-8445-8df931c76220"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("379b99f1-254e-559e-89f7-69f4c76e52e5"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("38d794d4-f9f6-5a57-8af2-60ea29b49fbd"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("39ccce05-2d26-51f9-9491-5d2bb1542608"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("39d315f5-54e5-57f2-a310-1094c5c6d401"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("3e1dabe2-36fe-5115-bffa-c751e1665eb9"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("3e9bfcf4-6b14-52e3-89dc-35664e764890"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("4040f307-b643-58f4-b935-32ed45849051"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("40c6a8fc-446a-5cff-8f46-5734d46fa21d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("4406cc1e-ad5c-5892-b8e8-050e28570c0d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("488d78fb-78e5-5fdd-b06e-abafdfe310d9"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("49df4f86-4aad-52f5-bb94-1773e02724db"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("49ee1dba-703a-5dd1-a5f0-35d2502ed1bf"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("4bddade3-3ea1-5a25-8eb6-13e8d28ea947"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("4c116c95-bdd3-575e-a46d-570651456d60"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("4d833b0f-f78d-59c2-b06f-897bfdb951ea"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("4dcc7a3c-b764-5558-8937-99e8e8e1ab91"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("4e6fe237-e136-5ac6-9ea9-63008cdaf9e1"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("500b01b8-be99-5a71-a515-da78e43d7567"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("51bc2c3a-44fe-539b-93ad-dab658702e82"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("51d76133-7f87-54fc-be65-6362967e77bb"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("52f5657c-50cc-52e9-be04-ac63c19056f7"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("5302d6a7-151b-5f16-bc4e-4b4bec50af3d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("550497d0-e506-5700-8b16-5eb1c913f04b"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("558ce65c-849e-56d4-81ea-3f7f07600ef0"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("5684d89e-2cd2-5f20-8b2e-342aff2a2ce0"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("56b3c5eb-fdbd-5877-8182-a655d8e38606"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("59285ea7-c661-5815-8c8a-5a0885cc68b5"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("59ba348c-a89c-5a32-aa57-2addd6a8b673"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("5b04a841-c0d0-57e5-8c1e-420a1b090a01"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("5be45ad2-4da2-5231-9757-9c4a6890308c"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("5c08709e-5487-5e9a-b846-f19c2c898a42"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("5d6cc32c-4594-51c2-8b0f-bc20d6d3adf9"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("5f3dbadd-80a8-5ad3-bbae-4cf7cc0a87f9"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("61073c6b-016a-5f43-aa63-3486dce4b2ad"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("61ef7419-7e78-55a7-bcce-e5292946272d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("634e6ee1-a313-50bd-bb95-8e8e2ad7fd8b"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("6461d841-af95-5253-995c-9f70512ef268"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("64709ed0-8f48-54b9-83cc-93a92b8e7c54"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("657ea6b6-bd5a-5e4b-8faf-781bd5fe5d4a"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("6629cf59-4867-5aad-8220-682fa511e416"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("664317a1-9d17-5908-a9b0-223de6a79542"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("66c17121-762c-56c5-9e45-495d9be09ed2"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("680bee40-c56a-5dd6-b393-9668190bed9a"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("682ead77-c44f-5ad6-b816-b59332a0ef7b"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("683f56b0-0f32-5782-878d-71fe308d404d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("68b60079-7c80-56aa-ac20-582b0c612444"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("69fba41c-1e2a-5f0f-a2fa-4b7500fb9955"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("6a371a08-996b-52d4-bccb-207d824e544f"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("6b077b8c-19dd-5cfe-b1e4-9feac81b1bf6"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("6b492ca4-ba9a-52ce-816d-ba48adba67f8"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("6b5f548f-95ce-5e75-9549-55116f59d6be"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("6b8e11e3-f9f5-5b7d-b1eb-b16d2821ceb2"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("6c7b4ad2-84d1-53a5-af0b-a57bab799910"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("6e22453b-e2ed-5853-b48d-62a0b4c5cd03"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("70d7bac9-bde4-54d0-8656-94d70ec02ee9"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("716d2f88-5098-5f65-80cb-688c009ad4b4"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("73a12f77-22d6-5504-a1df-82a06a33d933"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("73e210ce-6254-5e2a-9211-105a82a5849a"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("75027d69-6175-5391-9b1b-12f7d7579d1c"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("76acd190-5300-54f7-ac4c-2da30c6e7d6a"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("79614420-7641-592e-bdaf-1cd1873ef4cf"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("7ba7d01f-37d5-5b7c-9ce3-8e0800e4a8f3"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("7bb52d7f-7c4b-56ed-8193-e9adde418bbe"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("7bd3cf81-05c2-5abe-8b37-6b64ad45b34e"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("7dc8d3b0-9fe7-5d20-a688-53a61dab5975"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("7dd9ed11-d952-50d7-85b3-8ce5538115c4"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("7dffedb1-6885-5999-a4b3-6655907896cf"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("80b0c859-1fa8-5f03-bed5-b52e41d2ab17"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("8150aadb-afdb-54a8-a24b-41bcd257564e"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("821caba7-92c3-5d1a-b491-95ff57aed260"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("82533942-7631-5a3e-8c5f-483b5cc595aa"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("841e1fb1-2451-5721-a03b-fac05155ae43"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("84949394-ca92-5e93-a6ef-34c0aa7127d9"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("85b88b7c-0621-54bd-a30c-289269d5057d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("861c4c12-25d1-5828-bcdc-28f73c54fe6d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("89c25bfe-568b-5ed2-8dd8-8188e036ab87"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("8bb201a1-861c-510e-8775-28fd1862765c"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("8bdc876e-7bd5-5af2-928a-abd4eed57b74"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("8df0335d-6a7e-57fa-8d68-98dcf01c9acb"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("903f4b8b-7115-5749-b7fa-999eccacbd65"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("91c01bf4-0dd6-56ab-b48f-8235a6e4e0c4"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("91ef520b-8075-5e65-ad0f-03a1de96e133"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("93613e0a-10f7-5031-b903-1ab30aea6cc8"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("93a307ca-f100-52d9-9ce4-3ee803921077"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("95e5e01e-bc7e-5946-91d4-c3c758bb3942"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("96da4c9c-2fac-5931-9f28-e1a9ff715059"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("9914aa23-6a2a-5483-b8f9-2700eeed877e"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("9a7720a6-4381-5000-8e41-f2e8331f910b"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("9af8865d-3bf9-58e0-bdad-64c2322e291e"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("9bd94cd2-74d2-562f-b600-e03d9ee8de7d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("9be8c923-be9a-548d-96e0-636d25000db2"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("9c5bafb4-df81-52d4-a773-20ee9ac7df61"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("9e53e531-af77-54c4-bbe9-0a679493931d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("9f308f8c-1464-5a39-aef7-09c99c9df57f"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("9fe8a14a-478a-5c1b-ac8c-8a41f6ec6755"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("a0113795-98ed-5a31-ad79-ff4c11a77ad6"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("a177c8d5-98a4-5bbc-a905-388b1f4f1a85"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("a198c4f2-cfcb-5329-999f-5b820c996d9f"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("a24c2737-2a2c-5b22-aeee-deace784c3a6"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("a25cff38-c41e-556c-8a84-d6a5b299a2f8"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("a2dd830b-8c07-57e5-b6b9-b1ee6f61b8f3"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("a68e3328-0b27-5f8a-80c3-388386b1e433"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("a8369e72-9bb7-5b9b-a0c8-36fc31849432"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("a98298fd-a56e-5f61-854a-6f97f9b1f5bc"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("aa71a230-2290-591e-a5b2-b55c97b0b624"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("aead14f0-4bd2-5aa9-afcb-95071507c509"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("b03ca1b4-8639-596d-a74b-fda4d68c571e"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("b0e67381-a893-5ad0-a276-4464a0034b6e"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("b3d12789-8f2b-5640-b7be-8e67c22ddf6d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("b3ed23e9-1ca5-5f88-abfb-574587d442d5"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("b43e1710-83db-5d22-8b4e-1d73daca02c9"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("b5d84e90-5148-55e8-ae7c-629e21fc5ae5"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("b6a4966d-1de4-5d76-9cf1-a3f68209e427"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("b7197d82-9020-5a89-8b7d-c741e5deab02"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("b7d63f23-116e-5e65-b051-2751f32e500e"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("b8c95f9c-f173-5ce5-8907-a7a03f67597b"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("b9c68401-2fce-5106-b6f5-edc259228e7d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("bacd00d0-8449-5ae7-89e2-902a7f87494f"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("bae8877a-94da-5d6a-8dde-4286b4138257"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("be51a2af-4852-5c6a-8f62-f2dc2f466ea8"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("bef27845-def0-5a47-9f84-c61e93aed741"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("bf805c43-c1b1-5f6e-99b5-cb034af33a35"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("bff9a79e-4fa2-5e78-b1f0-9b4cc964ccd8"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("c16a7ee4-9345-5f10-9064-0ef2f5564470"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("c2007c8e-9cbb-5e8a-961f-9a89abceda87"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("c2f96f54-4621-5753-830c-19034aca4eaf"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("c31bcb33-e576-5b49-aa2d-6ea95e6a4bb4"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("c42e6328-6c36-5c23-b6b1-233ebb83b3ea"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("c6e55a9c-eb5c-5089-afcd-ccedd3ffac47"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("c859c3a8-0ef8-54a3-9bd5-25bc99d3f8fb"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("c8c1d1bc-cf5e-5cce-b2b3-90f154c2d45d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("c9e3898b-7baa-5c99-8f97-47168d15b0cb"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("ca78858c-f566-59f4-8e35-b5e34f1e257f"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("cb9be555-c9a7-5905-a0de-73f9b307c7f4"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("cbd9aaa6-aa5e-5a24-8354-08f2649d9963"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("cc776d81-0743-57bc-a35d-5116aa6286a9"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("ccb2bfc7-64a0-599e-99f8-d7440a4fc287"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("cd1aa48a-240c-5d86-b54e-0e8a01f8234d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("d1ccb3b3-3be3-59e3-92e3-7c958a2142d1"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("d2947524-4ccd-5eae-8186-4b16fc823aca"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("d367c318-19ed-59b1-b901-1d54eb985d14"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("d4f44945-6c29-52ba-bdb1-7c358640c94d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("d500c619-a1dc-5965-b6a7-7934c21bf72e"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("d506d1db-eb0c-57d0-96f8-bec8536ef239"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("d6687031-14b6-5a07-88a4-aded2ed4c454"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("d6e8ab11-7146-58d7-aa6b-e877c46536fc"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("d79490c4-13f7-5694-940f-51894a7e93c5"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("d8227fb0-af5e-5bf5-beba-0f184ae7d980"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("d82ac924-ef28-5095-994b-7b104926e818"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("d95d890e-d467-5370-b2a9-76a925fe76e4"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("da4a8d46-1df1-57b1-85ff-959ddf6f1075"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("da7d19eb-d462-55cc-bd0d-79da15758943"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("dacd87c0-10de-5b6a-bd14-36306a7b2316"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("db05514b-0bb3-596d-a4fb-23eca62825af"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("db779486-71bb-5c12-a08a-fe9b68de8c8f"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("df54d654-7c8b-5381-af2e-c08cd73a6ddf"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("dfd3f74d-4ef9-5ac9-a538-a8e4795aa80c"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("e0814619-fed2-569b-a654-24814353779c"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("e13585e2-baf7-535c-9c5e-b6b07ad5f41f"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("e279a198-7592-5fb7-a1af-a44f3abd0891"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("e2ab88d8-ed71-532d-9d36-eaf3f1184c69"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("e2d3623c-a056-522c-81b0-2421c35cad64"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("e4a25682-cde6-5c17-883b-13110a3d61b4"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("e5d9c1d8-2ffa-5b70-885c-5024eed36659"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("e68e11c5-9054-52bf-9220-31ecd09d9b09"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("e7a98ccf-1dd7-5039-a91a-d9a385980175"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("eac21aaa-cbd8-5a50-b644-59b658ec6a42"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("ec32c114-c56e-5d74-9245-233d879cf181"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("ec57dbb3-7fa0-5511-8a4e-ec4b9ae85e4f"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("ee4273aa-3a1f-5546-931c-e5ddf83ed2e6"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("eea11fc7-1266-585b-a20c-a7d8be645eb2"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("f034ec36-6caf-538d-a757-7133b2d00575"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("f253c8ba-fb0d-59d9-9fd3-cc12bef70474"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("f2785866-ee25-5800-a2b3-c46b1f2a3b36"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("f69d3652-5050-5b49-a700-e4677cd6af2d"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("f703d894-3a64-5e2e-b389-1cb99de6f756"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("f70c5c99-dafd-5b0b-9b7d-36412e027fb2"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("f76e5e0a-3540-5e76-8996-ac5d9858913c"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("f7b2cb23-3933-5621-9b68-e84579cc4e92"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("fa53b05e-7f91-556e-b65a-079215ad46a3"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("faf820e1-3e00-51af-aa55-c641ff4985e4"));

            migrationBuilder.DeleteData(
                table: "dictionary_entries",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: new Guid("fd012e02-7f12-552c-83cf-0ca38d04f4f4"));

            migrationBuilder.DropColumn(
                name: "Id",
                table: "dictionary_entries");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "dictionary_entries",
                type: "character varying(8)",
                maxLength: 8,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);

            migrationBuilder.AddPrimaryKey(
                name: "PK_dictionary_entries",
                table: "dictionary_entries",
                columns: new[] { "Key", "Value" });

            migrationBuilder.InsertData(
                table: "dictionary_entries",
                columns: new[] { "Key", "Value", "Code", "SortOrder" },
                values: new object[,]
                {
                    { "blood", "A(1)-", null, 4 },
                    { "blood", "A(1)+", null, 0 },
                    { "blood", "A(2)-", null, 5 },
                    { "blood", "A(2)+", null, 1 },
                    { "blood", "AB(4)-", null, 7 },
                    { "blood", "AB(4)+", null, 3 },
                    { "blood", "B(3)-", null, 6 },
                    { "blood", "B(3)+", null, 2 },
                    { "country", "Afghanistan", "AF", 0 },
                    { "country", "Albania", "AL", 1 },
                    { "country", "Algeria", "DZ", 2 },
                    { "country", "Andorra", "AD", 3 },
                    { "country", "Angola", "AO", 4 },
                    { "country", "Antigua & Barbuda", "AG", 5 },
                    { "country", "Argentina", "AR", 6 },
                    { "country", "Armenia", "AM", 7 },
                    { "country", "Australia", "AU", 8 },
                    { "country", "Austria", "AT", 9 },
                    { "country", "Azerbaijan", "AZ", 10 },
                    { "country", "Bahamas", "BS", 11 },
                    { "country", "Bahrain", "BH", 12 },
                    { "country", "Bangladesh", "BD", 13 },
                    { "country", "Barbados", "BB", 14 },
                    { "country", "Belarus", "BY", 15 },
                    { "country", "Belgium", "BE", 16 },
                    { "country", "Belize", "BZ", 17 },
                    { "country", "Benin", "BJ", 18 },
                    { "country", "Bhutan", "BT", 19 },
                    { "country", "Bolivia", "BO", 20 },
                    { "country", "Bosnia & Herzegovina", "BA", 21 },
                    { "country", "Botswana", "BW", 22 },
                    { "country", "Brazil", "BR", 23 },
                    { "country", "Brunei", "BN", 24 },
                    { "country", "Bulgaria", "BG", 25 },
                    { "country", "Burkina Faso", "BF", 26 },
                    { "country", "Burundi", "BI", 27 },
                    { "country", "Cabo Verde", "CV", 28 },
                    { "country", "Cambodia", "KH", 29 },
                    { "country", "Cameroon", "CM", 30 },
                    { "country", "Canada", "CA", 31 },
                    { "country", "Central African Republic", "CF", 32 },
                    { "country", "Chad", "TD", 33 },
                    { "country", "Chile", "CL", 34 },
                    { "country", "China", "CN", 35 },
                    { "country", "Colombia", "CO", 36 },
                    { "country", "Comoros", "KM", 37 },
                    { "country", "Congo", "CG", 38 },
                    { "country", "Congo (DRC)", "CD", 39 },
                    { "country", "Costa Rica", "CR", 40 },
                    { "country", "Croatia", "HR", 41 },
                    { "country", "Cuba", "CU", 42 },
                    { "country", "Cyprus", "CY", 43 },
                    { "country", "Czechia", "CZ", 44 },
                    { "country", "Denmark", "DK", 45 },
                    { "country", "Djibouti", "DJ", 46 },
                    { "country", "Dominica", "DM", 47 },
                    { "country", "Dominican Republic", "DO", 48 },
                    { "country", "Ecuador", "EC", 49 },
                    { "country", "Egypt", "EG", 50 },
                    { "country", "El Salvador", "SV", 51 },
                    { "country", "Equatorial Guinea", "GQ", 52 },
                    { "country", "Eritrea", "ER", 53 },
                    { "country", "Estonia", "EE", 54 },
                    { "country", "Eswatini", "SZ", 55 },
                    { "country", "Ethiopia", "ET", 56 },
                    { "country", "Fiji", "FJ", 57 },
                    { "country", "Finland", "FI", 58 },
                    { "country", "France", "FR", 59 },
                    { "country", "Gabon", "GA", 60 },
                    { "country", "Gambia", "GM", 61 },
                    { "country", "Georgia", "GE", 62 },
                    { "country", "Germany", "DE", 63 },
                    { "country", "Ghana", "GH", 64 },
                    { "country", "Greece", "GR", 65 },
                    { "country", "Grenada", "GD", 66 },
                    { "country", "Guatemala", "GT", 67 },
                    { "country", "Guinea", "GN", 68 },
                    { "country", "Guinea-Bissau", "GW", 69 },
                    { "country", "Guyana", "GY", 70 },
                    { "country", "Haiti", "HT", 71 },
                    { "country", "Honduras", "HN", 72 },
                    { "country", "Hungary", "HU", 73 },
                    { "country", "Iceland", "IS", 74 },
                    { "country", "India", "IN", 75 },
                    { "country", "Indonesia", "ID", 76 },
                    { "country", "Iran", "IR", 77 },
                    { "country", "Iraq", "IQ", 78 },
                    { "country", "Ireland", "IE", 79 },
                    { "country", "Israel", "IL", 80 },
                    { "country", "Italy", "IT", 81 },
                    { "country", "Jamaica", "JM", 82 },
                    { "country", "Japan", "JP", 83 },
                    { "country", "Jordan", "JO", 84 },
                    { "country", "Kazakhstan", "KZ", 85 },
                    { "country", "Kenya", "KE", 86 },
                    { "country", "Kiribati", "KI", 87 },
                    { "country", "Kuwait", "KW", 88 },
                    { "country", "Kyrgyzstan", "KG", 89 },
                    { "country", "Laos", "LA", 90 },
                    { "country", "Latvia", "LV", 91 },
                    { "country", "Lebanon", "LB", 92 },
                    { "country", "Lesotho", "LS", 93 },
                    { "country", "Liberia", "LR", 94 },
                    { "country", "Libya", "LY", 95 },
                    { "country", "Liechtenstein", "LI", 96 },
                    { "country", "Lithuania", "LT", 97 },
                    { "country", "Luxembourg", "LU", 98 },
                    { "country", "Madagascar", "MG", 99 },
                    { "country", "Malawi", "MW", 100 },
                    { "country", "Malaysia", "MY", 101 },
                    { "country", "Maldives", "MV", 102 },
                    { "country", "Mali", "ML", 103 },
                    { "country", "Malta", "MT", 104 },
                    { "country", "Marshall Islands", "MH", 105 },
                    { "country", "Mauritania", "MR", 106 },
                    { "country", "Mauritius", "MU", 107 },
                    { "country", "Mexico", "MX", 108 },
                    { "country", "Micronesia", "FM", 109 },
                    { "country", "Moldova", "MD", 110 },
                    { "country", "Monaco", "MC", 111 },
                    { "country", "Mongolia", "MN", 112 },
                    { "country", "Montenegro", "ME", 113 },
                    { "country", "Morocco", "MA", 114 },
                    { "country", "Mozambique", "MZ", 115 },
                    { "country", "Myanmar", "MM", 116 },
                    { "country", "Namibia", "NA", 117 },
                    { "country", "Nauru", "NR", 118 },
                    { "country", "Nepal", "NP", 119 },
                    { "country", "Netherlands", "NL", 120 },
                    { "country", "New Zealand", "NZ", 121 },
                    { "country", "Nicaragua", "NI", 122 },
                    { "country", "Niger", "NE", 123 },
                    { "country", "Nigeria", "NG", 124 },
                    { "country", "Norway", "NO", 125 },
                    { "country", "Oman", "OM", 126 },
                    { "country", "Pakistan", "PK", 127 },
                    { "country", "Palau", "PW", 128 },
                    { "country", "Panama", "PA", 129 },
                    { "country", "Papua New Guinea", "PG", 130 },
                    { "country", "Paraguay", "PY", 131 },
                    { "country", "Peru", "PE", 132 },
                    { "country", "Philippines", "PH", 133 },
                    { "country", "Poland", "PL", 134 },
                    { "country", "Portugal", "PT", 135 },
                    { "country", "Qatar", "QA", 136 },
                    { "country", "Romania", "RO", 137 },
                    { "country", "Russia", "RU", 138 },
                    { "country", "Rwanda", "RW", 139 },
                    { "country", "Samoa", "WS", 143 },
                    { "country", "San Marino", "SM", 144 },
                    { "country", "São Tomé & Príncipe", "ST", 145 },
                    { "country", "Saudi Arabia", "SA", 146 },
                    { "country", "Senegal", "SN", 147 },
                    { "country", "Serbia", "RS", 148 },
                    { "country", "Seychelles", "SC", 149 },
                    { "country", "Sierra Leone", "SL", 150 },
                    { "country", "Singapore", "SG", 151 },
                    { "country", "Slovakia", "SK", 152 },
                    { "country", "Slovenia", "SI", 153 },
                    { "country", "Solomon Islands", "SB", 154 },
                    { "country", "Somalia", "SO", 155 },
                    { "country", "South Africa", "ZA", 156 },
                    { "country", "South Sudan", "SS", 157 },
                    { "country", "Spain", "ES", 158 },
                    { "country", "Sri Lanka", "LK", 159 },
                    { "country", "St. Kitts & Nevis", "KN", 140 },
                    { "country", "St. Lucia", "LC", 141 },
                    { "country", "St. Vincent & Grenadines", "VC", 142 },
                    { "country", "Sudan", "SD", 160 },
                    { "country", "Suriname", "SR", 161 },
                    { "country", "Sweden", "SE", 162 },
                    { "country", "Switzerland", "CH", 163 },
                    { "country", "Syria", "SY", 164 },
                    { "country", "Taiwan", "TW", 165 },
                    { "country", "Tajikistan", "TJ", 166 },
                    { "country", "Tanzania", "TZ", 167 },
                    { "country", "Thailand", "TH", 168 },
                    { "country", "Timor-Leste", "TL", 169 },
                    { "country", "Togo", "TG", 170 },
                    { "country", "Tonga", "TO", 171 },
                    { "country", "Trinidad & Tobago", "TT", 172 },
                    { "country", "Tunisia", "TN", 173 },
                    { "country", "Turkey", "TR", 174 },
                    { "country", "Turkmenistan", "TM", 175 },
                    { "country", "Tuvalu", "TV", 176 },
                    { "country", "Uganda", "UG", 177 },
                    { "country", "Ukraine", "UA", 178 },
                    { "country", "United Arab Emirates", "AE", 179 },
                    { "country", "United Kingdom", "GB", 180 },
                    { "country", "United States", "US", 181 },
                    { "country", "Uruguay", "UY", 182 },
                    { "country", "Uzbekistan", "UZ", 183 },
                    { "country", "Vanuatu", "VU", 184 },
                    { "country", "Venezuela", "VE", 185 },
                    { "country", "Vietnam", "VN", 186 },
                    { "country", "Yemen", "YE", 187 },
                    { "country", "Zambia", "ZM", 188 },
                    { "country", "Zimbabwe", "ZW", 189 },
                    { "eyes", "Amber", null, 0 },
                    { "eyes", "Black", null, 6 },
                    { "eyes", "Blue", null, 1 },
                    { "eyes", "Brown", null, 2 },
                    { "eyes", "Green", null, 3 },
                    { "eyes", "Grey", null, 4 },
                    { "eyes", "Hazel", null, 5 },
                    { "hair", "Auburn", null, 4 },
                    { "hair", "Bald", null, 9 },
                    { "hair", "Black", null, 0 },
                    { "hair", "Blonde", null, 1 },
                    { "hair", "Brown", null, 2 },
                    { "hair", "Brunette", null, 3 },
                    { "hair", "Chestnut", null, 6 },
                    { "hair", "Grey", null, 7 },
                    { "hair", "Red", null, 5 },
                    { "hair", "White", null, 8 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_dictionary_entries_Key",
                table: "dictionary_entries",
                column: "Key");
        }
    }
}
