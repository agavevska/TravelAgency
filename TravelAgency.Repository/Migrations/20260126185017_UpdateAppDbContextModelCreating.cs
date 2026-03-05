using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelAgency.Repository.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAppDbContextModelCreating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "Description",
                value: "Paris is the capital of France and one of the most visited cities in the world.Known for its romantic atmosphere, iconic landmarks such as the Eiffel Tower, the Louvre Museum, and Notre-Dame Cathedral, Paris offers a rich blend of history, art, fashion, and gastronomy. The city is ideal for cultural trips, city breaks,romantic getaways, and culinary experiences.");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "Description",
                value: "Rome is the capital of Italy and a city where ancient history meets modern life.Home to world-famous attractions such as the Colosseum, Roman Forum, and Vatican City,Rome offers a unique experience filled with historical monuments, art, architecture,and traditional Italian cuisine. Perfect for travelers interested in history, culture,and authentic Mediterranean experiences.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "Description",
                value: "City of Light");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "Description",
                value: "Historic city");
        }
    }
}
