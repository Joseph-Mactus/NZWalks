using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TestApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedingDataForDifficultiesAndRegions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("66246dcf-3f31-4081-920b-9d96771436d7"), "Easy" },
                    { new Guid("9cc67014-a548-4e6c-985f-d15e678891a3"), "Medium" },
                    { new Guid("c6b52700-eb3c-49ea-aadc-8694626b36a6"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "ImgUrl", "Name" },
                values: new object[,]
                {
                    { new Guid("66e3db30-10c3-48cf-a609-7d03e2e44953"), "NSN", "https://example.com/nelson.jpg", "Nelson" },
                    { new Guid("974a0b82-e62f-4e07-b4bd-561f5f2272cd"), "STL", "https://example.com/southland.jpg", "Southland" },
                    { new Guid("9c7b0c82-3e51-40dd-b99b-0a22c8917dba"), "WLG", "https://example.com/wellington.jpg", "Wellington" },
                    { new Guid("9d38fc25-b457-4506-a9ea-18edb08c2f66"), "AKL", "https://example.com/auckland.jpg", "Auckland" },
                    { new Guid("ce0d24d1-414b-4799-a04e-d9cf09119e4a"), "BOP", "https://example.com/bay-of-plenty.jpg", "Bay Of Plenty" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("66246dcf-3f31-4081-920b-9d96771436d7"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("9cc67014-a548-4e6c-985f-d15e678891a3"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("c6b52700-eb3c-49ea-aadc-8694626b36a6"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("66e3db30-10c3-48cf-a609-7d03e2e44953"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("974a0b82-e62f-4e07-b4bd-561f5f2272cd"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("9c7b0c82-3e51-40dd-b99b-0a22c8917dba"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("9d38fc25-b457-4506-a9ea-18edb08c2f66"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("ce0d24d1-414b-4799-a04e-d9cf09119e4a"));
        }
    }
}
