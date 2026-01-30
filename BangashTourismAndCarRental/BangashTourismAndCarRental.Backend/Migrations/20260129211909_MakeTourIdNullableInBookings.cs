using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BangashTourismAndCarRental.Backend.Migrations
{
    /// <inheritdoc />
    public partial class MakeTourIdNullableInBookings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Cars_CarId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_TourPackages_TourId",
                table: "Bookings");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Cars_CarId",
                table: "Bookings",
                column: "CarId",
                principalTable: "Cars",
                principalColumn: "CarId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_TourPackages_TourId",
                table: "Bookings",
                column: "TourId",
                principalTable: "TourPackages",
                principalColumn: "TourId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Cars_CarId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_TourPackages_TourId",
                table: "Bookings");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Cars_CarId",
                table: "Bookings",
                column: "CarId",
                principalTable: "Cars",
                principalColumn: "CarId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_TourPackages_TourId",
                table: "Bookings",
                column: "TourId",
                principalTable: "TourPackages",
                principalColumn: "TourId");
        }
    }
}
