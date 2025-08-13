#nullable disable

namespace Eventmanagement.Migrations
{
    /// <inheritdoc />
    public partial class AddEventSeatUnitTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventAttachment_EventBasics_Event_Id",
                table: "EventAttachment");

            migrationBuilder.DropForeignKey(
                name: "FK_EventSeatUnit_EventBasics_Event_Id",
                table: "EventSeatUnit");

            migrationBuilder.DropForeignKey(
                name: "FK_EventSeatUnit_SeatUnits_SeatUnit_Id",
                table: "EventSeatUnit");

            migrationBuilder.DropForeignKey(
                name: "FK_EventSession_EventBasics_Event_Id",
                table: "EventSession");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EventSession",
                table: "EventSession");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EventSeatUnit",
                table: "EventSeatUnit");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EventAttachment",
                table: "EventAttachment");

            migrationBuilder.RenameTable(
                name: "EventSession",
                newName: "EventSessions");

            migrationBuilder.RenameTable(
                name: "EventSeatUnit",
                newName: "EventSeatUnits");

            migrationBuilder.RenameTable(
                name: "EventAttachment",
                newName: "EventAttachments");

            migrationBuilder.RenameIndex(
                name: "IX_EventSession_Event_Id",
                table: "EventSessions",
                newName: "IX_EventSessions_Event_Id");

            migrationBuilder.RenameIndex(
                name: "IX_EventSeatUnit_SeatUnit_Id",
                table: "EventSeatUnits",
                newName: "IX_EventSeatUnits_SeatUnit_Id");

            migrationBuilder.RenameIndex(
                name: "IX_EventSeatUnit_Event_Id",
                table: "EventSeatUnits",
                newName: "IX_EventSeatUnits_Event_Id");

            migrationBuilder.RenameIndex(
                name: "IX_EventAttachment_Event_Id",
                table: "EventAttachments",
                newName: "IX_EventAttachments_Event_Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EventSessions",
                table: "EventSessions",
                column: "EventSession_Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EventSeatUnits",
                table: "EventSeatUnits",
                column: "EventSeatUnit_Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EventAttachments",
                table: "EventAttachments",
                column: "EventAttachment_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EventAttachments_EventBasics_Event_Id",
                table: "EventAttachments",
                column: "Event_Id",
                principalTable: "EventBasics",
                principalColumn: "Event_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventSeatUnits_EventBasics_Event_Id",
                table: "EventSeatUnits",
                column: "Event_Id",
                principalTable: "EventBasics",
                principalColumn: "Event_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventSeatUnits_SeatUnits_SeatUnit_Id",
                table: "EventSeatUnits",
                column: "SeatUnit_Id",
                principalTable: "SeatUnits",
                principalColumn: "SeatUnit_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventSessions_EventBasics_Event_Id",
                table: "EventSessions",
                column: "Event_Id",
                principalTable: "EventBasics",
                principalColumn: "Event_Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventAttachments_EventBasics_Event_Id",
                table: "EventAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_EventSeatUnits_EventBasics_Event_Id",
                table: "EventSeatUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_EventSeatUnits_SeatUnits_SeatUnit_Id",
                table: "EventSeatUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_EventSessions_EventBasics_Event_Id",
                table: "EventSessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EventSessions",
                table: "EventSessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EventSeatUnits",
                table: "EventSeatUnits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EventAttachments",
                table: "EventAttachments");

            migrationBuilder.RenameTable(
                name: "EventSessions",
                newName: "EventSession");

            migrationBuilder.RenameTable(
                name: "EventSeatUnits",
                newName: "EventSeatUnit");

            migrationBuilder.RenameTable(
                name: "EventAttachments",
                newName: "EventAttachment");

            migrationBuilder.RenameIndex(
                name: "IX_EventSessions_Event_Id",
                table: "EventSession",
                newName: "IX_EventSession_Event_Id");

            migrationBuilder.RenameIndex(
                name: "IX_EventSeatUnits_SeatUnit_Id",
                table: "EventSeatUnit",
                newName: "IX_EventSeatUnit_SeatUnit_Id");

            migrationBuilder.RenameIndex(
                name: "IX_EventSeatUnits_Event_Id",
                table: "EventSeatUnit",
                newName: "IX_EventSeatUnit_Event_Id");

            migrationBuilder.RenameIndex(
                name: "IX_EventAttachments_Event_Id",
                table: "EventAttachment",
                newName: "IX_EventAttachment_Event_Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EventSession",
                table: "EventSession",
                column: "EventSession_Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EventSeatUnit",
                table: "EventSeatUnit",
                column: "EventSeatUnit_Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EventAttachment",
                table: "EventAttachment",
                column: "EventAttachment_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EventAttachment_EventBasics_Event_Id",
                table: "EventAttachment",
                column: "Event_Id",
                principalTable: "EventBasics",
                principalColumn: "Event_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventSeatUnit_EventBasics_Event_Id",
                table: "EventSeatUnit",
                column: "Event_Id",
                principalTable: "EventBasics",
                principalColumn: "Event_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventSeatUnit_SeatUnits_SeatUnit_Id",
                table: "EventSeatUnit",
                column: "SeatUnit_Id",
                principalTable: "SeatUnits",
                principalColumn: "SeatUnit_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventSession_EventBasics_Event_Id",
                table: "EventSession",
                column: "Event_Id",
                principalTable: "EventBasics",
                principalColumn: "Event_Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
