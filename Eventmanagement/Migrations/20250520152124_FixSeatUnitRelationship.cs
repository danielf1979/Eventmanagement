#nullable disable

namespace Eventmanagement.Migrations
{
    /// <inheritdoc />
    public partial class FixSeatUnitRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventSeatUnit_SeatUnit_SeatUnit_Id",
                table: "EventSeatUnit");

            migrationBuilder.DropForeignKey(
                name: "FK_SeatUnit_Locations_Location_Id",
                table: "SeatUnit");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SeatUnit",
                table: "SeatUnit");

            migrationBuilder.RenameTable(
                name: "SeatUnit",
                newName: "SeatUnits");

            migrationBuilder.RenameIndex(
                name: "IX_SeatUnit_Location_Id",
                table: "SeatUnits",
                newName: "IX_SeatUnits_Location_Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SeatUnits",
                table: "SeatUnits",
                column: "SeatUnit_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EventSeatUnit_SeatUnits_SeatUnit_Id",
                table: "EventSeatUnit",
                column: "SeatUnit_Id",
                principalTable: "SeatUnits",
                principalColumn: "SeatUnit_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SeatUnits_Locations_Location_Id",
                table: "SeatUnits",
                column: "Location_Id",
                principalTable: "Locations",
                principalColumn: "Location_Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventSeatUnit_SeatUnits_SeatUnit_Id",
                table: "EventSeatUnit");

            migrationBuilder.DropForeignKey(
                name: "FK_SeatUnits_Locations_Location_Id",
                table: "SeatUnits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SeatUnits",
                table: "SeatUnits");

            migrationBuilder.RenameTable(
                name: "SeatUnits",
                newName: "SeatUnit");

            migrationBuilder.RenameIndex(
                name: "IX_SeatUnits_Location_Id",
                table: "SeatUnit",
                newName: "IX_SeatUnit_Location_Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SeatUnit",
                table: "SeatUnit",
                column: "SeatUnit_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EventSeatUnit_SeatUnit_SeatUnit_Id",
                table: "EventSeatUnit",
                column: "SeatUnit_Id",
                principalTable: "SeatUnit",
                principalColumn: "SeatUnit_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SeatUnit_Locations_Location_Id",
                table: "SeatUnit",
                column: "Location_Id",
                principalTable: "Locations",
                principalColumn: "Location_Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
