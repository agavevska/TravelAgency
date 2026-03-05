using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelAgency.Repository.Migrations
{
    /// <inheritdoc />
    public partial class changedAppDbContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Booking_AspNetUsers_TravelAgencyApplicationUserId",
                table: "Booking");

            migrationBuilder.DropForeignKey(
                name: "FK_BookingItem_Booking_BookingId",
                table: "BookingItem");

            migrationBuilder.DropForeignKey(
                name: "FK_BookingItem_TravelOffer_TravelOfferId",
                table: "BookingItem");

            migrationBuilder.DropForeignKey(
                name: "FK_Cart_AspNetUsers_TravelAgencyApplicationUserId",
                table: "Cart");

            migrationBuilder.DropForeignKey(
                name: "FK_CartItem_Cart_CartId",
                table: "CartItem");

            migrationBuilder.DropForeignKey(
                name: "FK_CartItem_TravelOffer_TravelOfferId",
                table: "CartItem");

            migrationBuilder.DropForeignKey(
                name: "FK_TravelOffer_Destination_DestinationId",
                table: "TravelOffer");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TravelOffer",
                table: "TravelOffer");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Destination",
                table: "Destination");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CartItem",
                table: "CartItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cart",
                table: "Cart");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookingItem",
                table: "BookingItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Booking",
                table: "Booking");

            migrationBuilder.RenameTable(
                name: "TravelOffer",
                newName: "TravelOffers");

            migrationBuilder.RenameTable(
                name: "Destination",
                newName: "Destinations");

            migrationBuilder.RenameTable(
                name: "CartItem",
                newName: "CartItems");

            migrationBuilder.RenameTable(
                name: "Cart",
                newName: "Carts");

            migrationBuilder.RenameTable(
                name: "BookingItem",
                newName: "BookingItems");

            migrationBuilder.RenameTable(
                name: "Booking",
                newName: "Bookings");

            migrationBuilder.RenameIndex(
                name: "IX_TravelOffer_DestinationId",
                table: "TravelOffers",
                newName: "IX_TravelOffers_DestinationId");

            migrationBuilder.RenameIndex(
                name: "IX_CartItem_TravelOfferId",
                table: "CartItems",
                newName: "IX_CartItems_TravelOfferId");

            migrationBuilder.RenameIndex(
                name: "IX_CartItem_CartId",
                table: "CartItems",
                newName: "IX_CartItems_CartId");

            migrationBuilder.RenameIndex(
                name: "IX_Cart_TravelAgencyApplicationUserId",
                table: "Carts",
                newName: "IX_Carts_TravelAgencyApplicationUserId");

            migrationBuilder.RenameIndex(
                name: "IX_BookingItem_TravelOfferId",
                table: "BookingItems",
                newName: "IX_BookingItems_TravelOfferId");

            migrationBuilder.RenameIndex(
                name: "IX_BookingItem_BookingId",
                table: "BookingItems",
                newName: "IX_BookingItems_BookingId");

            migrationBuilder.RenameIndex(
                name: "IX_Booking_TravelAgencyApplicationUserId",
                table: "Bookings",
                newName: "IX_Bookings_TravelAgencyApplicationUserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TravelOffers",
                table: "TravelOffers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Destinations",
                table: "Destinations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CartItems",
                table: "CartItems",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Carts",
                table: "Carts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookingItems",
                table: "BookingItems",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Bookings",
                table: "Bookings",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BookingItems_Bookings_BookingId",
                table: "BookingItems",
                column: "BookingId",
                principalTable: "Bookings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BookingItems_TravelOffers_TravelOfferId",
                table: "BookingItems",
                column: "TravelOfferId",
                principalTable: "TravelOffers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_AspNetUsers_TravelAgencyApplicationUserId",
                table: "Bookings",
                column: "TravelAgencyApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CartItems_Carts_CartId",
                table: "CartItems",
                column: "CartId",
                principalTable: "Carts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CartItems_TravelOffers_TravelOfferId",
                table: "CartItems",
                column: "TravelOfferId",
                principalTable: "TravelOffers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_AspNetUsers_TravelAgencyApplicationUserId",
                table: "Carts",
                column: "TravelAgencyApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TravelOffers_Destinations_DestinationId",
                table: "TravelOffers",
                column: "DestinationId",
                principalTable: "Destinations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookingItems_Bookings_BookingId",
                table: "BookingItems");

            migrationBuilder.DropForeignKey(
                name: "FK_BookingItems_TravelOffers_TravelOfferId",
                table: "BookingItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_AspNetUsers_TravelAgencyApplicationUserId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_CartItems_Carts_CartId",
                table: "CartItems");

            migrationBuilder.DropForeignKey(
                name: "FK_CartItems_TravelOffers_TravelOfferId",
                table: "CartItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Carts_AspNetUsers_TravelAgencyApplicationUserId",
                table: "Carts");

            migrationBuilder.DropForeignKey(
                name: "FK_TravelOffers_Destinations_DestinationId",
                table: "TravelOffers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TravelOffers",
                table: "TravelOffers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Destinations",
                table: "Destinations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Carts",
                table: "Carts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CartItems",
                table: "CartItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Bookings",
                table: "Bookings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookingItems",
                table: "BookingItems");

            migrationBuilder.RenameTable(
                name: "TravelOffers",
                newName: "TravelOffer");

            migrationBuilder.RenameTable(
                name: "Destinations",
                newName: "Destination");

            migrationBuilder.RenameTable(
                name: "Carts",
                newName: "Cart");

            migrationBuilder.RenameTable(
                name: "CartItems",
                newName: "CartItem");

            migrationBuilder.RenameTable(
                name: "Bookings",
                newName: "Booking");

            migrationBuilder.RenameTable(
                name: "BookingItems",
                newName: "BookingItem");

            migrationBuilder.RenameIndex(
                name: "IX_TravelOffers_DestinationId",
                table: "TravelOffer",
                newName: "IX_TravelOffer_DestinationId");

            migrationBuilder.RenameIndex(
                name: "IX_Carts_TravelAgencyApplicationUserId",
                table: "Cart",
                newName: "IX_Cart_TravelAgencyApplicationUserId");

            migrationBuilder.RenameIndex(
                name: "IX_CartItems_TravelOfferId",
                table: "CartItem",
                newName: "IX_CartItem_TravelOfferId");

            migrationBuilder.RenameIndex(
                name: "IX_CartItems_CartId",
                table: "CartItem",
                newName: "IX_CartItem_CartId");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_TravelAgencyApplicationUserId",
                table: "Booking",
                newName: "IX_Booking_TravelAgencyApplicationUserId");

            migrationBuilder.RenameIndex(
                name: "IX_BookingItems_TravelOfferId",
                table: "BookingItem",
                newName: "IX_BookingItem_TravelOfferId");

            migrationBuilder.RenameIndex(
                name: "IX_BookingItems_BookingId",
                table: "BookingItem",
                newName: "IX_BookingItem_BookingId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TravelOffer",
                table: "TravelOffer",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Destination",
                table: "Destination",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cart",
                table: "Cart",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CartItem",
                table: "CartItem",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Booking",
                table: "Booking",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookingItem",
                table: "BookingItem",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_AspNetUsers_TravelAgencyApplicationUserId",
                table: "Booking",
                column: "TravelAgencyApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BookingItem_Booking_BookingId",
                table: "BookingItem",
                column: "BookingId",
                principalTable: "Booking",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BookingItem_TravelOffer_TravelOfferId",
                table: "BookingItem",
                column: "TravelOfferId",
                principalTable: "TravelOffer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Cart_AspNetUsers_TravelAgencyApplicationUserId",
                table: "Cart",
                column: "TravelAgencyApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CartItem_Cart_CartId",
                table: "CartItem",
                column: "CartId",
                principalTable: "Cart",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CartItem_TravelOffer_TravelOfferId",
                table: "CartItem",
                column: "TravelOfferId",
                principalTable: "TravelOffer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TravelOffer_Destination_DestinationId",
                table: "TravelOffer",
                column: "DestinationId",
                principalTable: "Destination",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
