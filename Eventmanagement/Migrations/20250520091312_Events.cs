#nullable disable

namespace Eventmanagement.Migrations
{
    /// <inheritdoc />
    public partial class Events : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EventBasics",
                columns: table => new
                {
                    Event_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Category = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Location_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Organizer_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaxParticipants = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    TicketSaleOpen = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventBasics", x => x.Event_Id);
                    table.ForeignKey(
                        name: "FK_EventBasics_Locations_Location_Id",
                        column: x => x.Location_Id,
                        principalTable: "Locations",
                        principalColumn: "Location_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventBasics_Organizers_Organizer_Id",
                        column: x => x.Organizer_Id,
                        principalTable: "Organizers",
                        principalColumn: "Organizer_Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "EventAttachment",
                columns: table => new
                {
                    EventAttachment_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Event_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MimeType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileContent = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventAttachment", x => x.EventAttachment_Id);
                    table.ForeignKey(
                        name: "FK_EventAttachment_EventBasics_Event_Id",
                        column: x => x.Event_Id,
                        principalTable: "EventBasics",
                        principalColumn: "Event_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventSeatUnit",
                columns: table => new
                {
                    EventSeatUnit_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Event_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SeatUnit_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TicketPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventSeatUnit", x => x.EventSeatUnit_Id);
                    table.ForeignKey(
                        name: "FK_EventSeatUnit_EventBasics_Event_Id",
                        column: x => x.Event_Id,
                        principalTable: "EventBasics",
                        principalColumn: "Event_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventSeatUnit_SeatUnit_SeatUnit_Id",
                        column: x => x.SeatUnit_Id,
                        principalTable: "SeatUnit",
                        principalColumn: "SeatUnit_Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "EventSession",
                columns: table => new
                {
                    EventSession_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Event_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    Speaker = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventSession", x => x.EventSession_Id);
                    table.ForeignKey(
                        name: "FK_EventSession_EventBasics_Event_Id",
                        column: x => x.Event_Id,
                        principalTable: "EventBasics",
                        principalColumn: "Event_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventAttachment_Event_Id",
                table: "EventAttachment",
                column: "Event_Id");

            migrationBuilder.CreateIndex(
                name: "IX_EventBasics_Location_Id",
                table: "EventBasics",
                column: "Location_Id");

            migrationBuilder.CreateIndex(
                name: "IX_EventBasics_Organizer_Id",
                table: "EventBasics",
                column: "Organizer_Id");

            migrationBuilder.CreateIndex(
                name: "IX_EventSeatUnit_Event_Id",
                table: "EventSeatUnit",
                column: "Event_Id");

            migrationBuilder.CreateIndex(
                name: "IX_EventSeatUnit_SeatUnit_Id",
                table: "EventSeatUnit",
                column: "SeatUnit_Id");

            migrationBuilder.CreateIndex(
                name: "IX_EventSession_Event_Id",
                table: "EventSession",
                column: "Event_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventAttachment");

            migrationBuilder.DropTable(
                name: "EventSeatUnit");

            migrationBuilder.DropTable(
                name: "EventSession");

            migrationBuilder.DropTable(
                name: "EventBasics");
        }
    }
}
