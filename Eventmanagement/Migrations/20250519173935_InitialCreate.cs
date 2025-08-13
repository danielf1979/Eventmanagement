#nullable disable

namespace Eventmanagement.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LogIns",
                columns: table => new
                {
                    LogIn_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LogIn_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LogIn_Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogIns", x => x.LogIn_Id);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Customer_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Customer_Role = table.Column<int>(type: "int", nullable: false),
                    Customer_FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Customer_LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Customer_DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    Customer_StreetName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Customer_StreetNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Customer_ApartmentNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Customer_ZIP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Customer_City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Customer_State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Customer_Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Customer_Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Customer_Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Customer_RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Customer_IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    Customer_ProfileImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Customer_ProfileBio = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Customer_Id);
                    table.ForeignKey(
                        name: "FK_Customers_LogIns_Customer_Id",
                        column: x => x.Customer_Id,
                        principalTable: "LogIns",
                        principalColumn: "LogIn_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InternalCoworkers",
                columns: table => new
                {
                    InternalCoworker_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InternalCoworker_Role = table.Column<int>(type: "int", nullable: false),
                    InternalCoworker_FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InternalCoworker_LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InternalCoworker_DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    InternalCoworker_StreetName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InternalCoworker_StreetNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InternalCoworker_ApartmentNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternalCoworker_ZIP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InternalCoworker_City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InternalCoworker_State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternalCoworker_Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InternalCoworker_Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InternalCoworker_Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InternalCoworker_MonthlySalary = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false),
                    InternalCoworker_EntryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InternalCoworker_ExitDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InternalCoworker_RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InternalCoworker_IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    InternalCoworker_ProfileImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternalCoworker_ProfileBio = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternalCoworkers", x => x.InternalCoworker_Id);
                    table.ForeignKey(
                        name: "FK_InternalCoworkers_LogIns_InternalCoworker_Id",
                        column: x => x.InternalCoworker_Id,
                        principalTable: "LogIns",
                        principalColumn: "LogIn_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    Location_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Location_Role = table.Column<int>(type: "int", nullable: false),
                    Location_CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location_ContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location_FIN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location_StreetName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location_StreetNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location_ApartmentNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Location_ZIP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location_City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location_State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Location_Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location_Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location_Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location_WebSiteURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Location_SeatingsAmount = table.Column<int>(type: "int", nullable: false),
                    Location_StandingsAmount = table.Column<int>(type: "int", nullable: false),
                    Location_RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Location_IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    Location_ProfileImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Location_ProfileBio = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Location_Id);
                    table.ForeignKey(
                        name: "FK_Locations_LogIns_Location_Id",
                        column: x => x.Location_Id,
                        principalTable: "LogIns",
                        principalColumn: "LogIn_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Moderators",
                columns: table => new
                {
                    Moderator_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Moderator_Role = table.Column<int>(type: "int", nullable: false),
                    Moderator_FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moderator_LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moderator_DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    Moderator_Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moderator_Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moderator_WebSiteURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Moderator_EventSalary = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    Moderator_RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Moderator_IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    Moderator_ProfileImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Moderator_ProfileBio = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Moderators", x => x.Moderator_Id);
                    table.ForeignKey(
                        name: "FK_Moderators_LogIns_Moderator_Id",
                        column: x => x.Moderator_Id,
                        principalTable: "LogIns",
                        principalColumn: "LogIn_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Organizers",
                columns: table => new
                {
                    Organizer_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Organizer_Role = table.Column<int>(type: "int", nullable: false),
                    Organizer_CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Organizer_ContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Organizer_FIN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Organizer_StreetName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Organizer_StreetNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Organizer_ApartmentNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Organizer_ZIP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Organizer_City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Organizer_State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Organizer_Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Organizer_Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Organizer_Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Organizer_WebSiteURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Organizer_RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Organizer_IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    Organizer_ProfileImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Organizer_ProfileBio = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizers", x => x.Organizer_Id);
                    table.ForeignKey(
                        name: "FK_Organizers_LogIns_Organizer_Id",
                        column: x => x.Organizer_Id,
                        principalTable: "LogIns",
                        principalColumn: "LogIn_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Performers",
                columns: table => new
                {
                    Performer_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Performer_Role = table.Column<int>(type: "int", nullable: false),
                    Performer_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Performer_DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    Performer_Management = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Performer_Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Performer_Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Performer_WebSiteURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Performer_EventSalary = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: false),
                    Performer_RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Performer_IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    Performer_ProfileImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Performer_ProfileBio = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Performers", x => x.Performer_Id);
                    table.ForeignKey(
                        name: "FK_Performers_LogIns_Performer_Id",
                        column: x => x.Performer_Id,
                        principalTable: "LogIns",
                        principalColumn: "LogIn_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table => new
                {
                    UserProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfiles", x => x.UserProfileId);
                    table.ForeignKey(
                        name: "FK_UserProfiles_LogIns_UserProfileId",
                        column: x => x.UserProfileId,
                        principalTable: "LogIns",
                        principalColumn: "LogIn_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SeatUnit",
                columns: table => new
                {
                    SeatUnit_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Location_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BlockType = table.Column<int>(type: "int", nullable: false),
                    BlockName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Block_Position = table.Column<int>(type: "int", nullable: true),
                    Level = table.Column<int>(type: "int", nullable: false),
                    Level_Position = table.Column<int>(type: "int", nullable: false),
                    Box = table.Column<int>(type: "int", nullable: false),
                    Box_Position = table.Column<int>(type: "int", nullable: false),
                    Row = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Row_Position = table.Column<int>(type: "int", nullable: true),
                    SeatNumber = table.Column<int>(type: "int", nullable: false),
                    Seat_Position = table.Column<int>(type: "int", nullable: true),
                    IsStandingArea = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeatUnit", x => x.SeatUnit_Id);
                    table.ForeignKey(
                        name: "FK_SeatUnit_Locations_Location_Id",
                        column: x => x.Location_Id,
                        principalTable: "Locations",
                        principalColumn: "Location_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SeatUnit_Location_Id",
                table: "SeatUnit",
                column: "Location_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "InternalCoworkers");

            migrationBuilder.DropTable(
                name: "Moderators");

            migrationBuilder.DropTable(
                name: "Organizers");

            migrationBuilder.DropTable(
                name: "Performers");

            migrationBuilder.DropTable(
                name: "SeatUnit");

            migrationBuilder.DropTable(
                name: "UserProfiles");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "LogIns");
        }
    }
}
