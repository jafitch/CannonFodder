using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IMJF.CannonFodder.PL.Migrations
{
    /// <inheritdoc />
    public partial class CreateDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblShipType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Size = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblShipType_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblUser",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: false),
                    Password = table.Column<string>(type: "varchar(28)", unicode: false, maxLength: 28, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUser_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblGame",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    User1Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    User2Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    User1Turn = table.Column<bool>(type: "bit", nullable: false),
                    WinnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GameState = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblGame_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblGame_tblUser_User1Id",
                        column: x => x.User1Id,
                        principalTable: "tblUser",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblGame_tblUser_User2Id",
                        column: x => x.User2Id,
                        principalTable: "tblUser",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblGame_tblUser_WinnerId",
                        column: x => x.WinnerId,
                        principalTable: "tblUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tblMove",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GameId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AttackUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowCoord = table.Column<int>(type: "int", nullable: false),
                    ColCoord = table.Column<int>(type: "int", nullable: false),
                    Result = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblMove_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblMove_tblGame_GameId",
                        column: x => x.GameId,
                        principalTable: "tblGame",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblMove_tblUser_AttackUserId",
                        column: x => x.AttackUserId,
                        principalTable: "tblUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tblShip",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShipTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsSunk = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GameId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblShip_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblShip_tblGame_GameId",
                        column: x => x.GameId,
                        principalTable: "tblGame",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblShip_tblShipType_ShipTypeId",
                        column: x => x.ShipTypeId,
                        principalTable: "tblShipType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblShip_tblUser_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tblShipCoordinate",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShipId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowCoord = table.Column<int>(type: "int", nullable: false),
                    ColCoord = table.Column<int>(type: "int", nullable: false),
                    IsHit = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblShipCoordinate_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblShipCoordinate_tblShip_ShipId",
                        column: x => x.ShipId,
                        principalTable: "tblShip",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "tblShipType",
                columns: new[] { "Id", "Name", "Size" },
                values: new object[,]
                {
                    { new Guid("034e5215-c064-4a3e-90db-b65a88e1128f"), "Dread Kraken", 5 },
                    { new Guid("08c1feb5-3873-4279-bf3e-ccb007226e8f"), "Reaper", 3 },
                    { new Guid("36f20cf6-c98c-4e39-a1cb-8648c75ebeb8"), "Sea Serpent", 3 },
                    { new Guid("561eb026-11b2-4cfc-a73b-f16d4ff9354c"), "Cutlass", 2 },
                    { new Guid("ae404ef3-350b-4538-a4d3-67d5db458414"), "Other", -1 },
                    { new Guid("ef862c04-d97a-4779-b65e-b1d291b338a5"), "Iron Maiden", 4 }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[,]
                {
                    { new Guid("7328505c-8170-4ff9-8126-60830d314e09"), "k1qPsarxDzffHnPAnswhLcO4qwg=", "jfitch" },
                    { new Guid("779367e4-1d99-4df5-81d5-c57dfd415d6a"), "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "imccurdie" },
                    { new Guid("a3a2e408-daa4-4ee8-8a71-9759c7492600"), "bmpvIIa7X+Xb/RfY1fUC1IdZg0s=", "Other" },
                    { new Guid("a90aced3-abac-4f4d-a829-cd62b8f6031b"), "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "bfoote" }
                });

            migrationBuilder.InsertData(
                table: "tblGame",
                columns: new[] { "Id", "EndedAt", "GameState", "StartedAt", "User1Id", "User1Turn", "User2Id", "WinnerId" },
                values: new object[,]
                {
                    { new Guid("427f7970-2958-4e8f-8ca5-0f8f32056dcc"), null, "In Progress", new DateTime(2026, 10, 16, 14, 57, 20, 701, DateTimeKind.Local).AddTicks(8849), new Guid("a3a2e408-daa4-4ee8-8a71-9759c7492600"), false, new Guid("7328505c-8170-4ff9-8126-60830d314e09"), null },
                    { new Guid("66907595-84cf-40dd-bffe-a18657f3e5be"), null, "In Progress", new DateTime(2026, 10, 16, 14, 57, 20, 701, DateTimeKind.Local).AddTicks(8828), new Guid("a90aced3-abac-4f4d-a829-cd62b8f6031b"), true, new Guid("a3a2e408-daa4-4ee8-8a71-9759c7492600"), null },
                    { new Guid("6caeef94-7776-4818-a603-df5319e88f3a"), null, "In Progress", new DateTime(2026, 10, 16, 14, 57, 20, 692, DateTimeKind.Local).AddTicks(9255), new Guid("7328505c-8170-4ff9-8126-60830d314e09"), true, new Guid("779367e4-1d99-4df5-81d5-c57dfd415d6a"), null },
                    { new Guid("6e30641d-b794-4f1d-9f58-9016004e863b"), new DateTime(2023, 10, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), "Done", new DateTime(2023, 10, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new Guid("779367e4-1d99-4df5-81d5-c57dfd415d6a"), false, new Guid("a90aced3-abac-4f4d-a829-cd62b8f6031b"), null }
                });

            migrationBuilder.InsertData(
                table: "tblMove",
                columns: new[] { "Id", "AttackUserId", "ColCoord", "GameId", "Result", "RowCoord" },
                values: new object[,]
                {
                    { new Guid("13e028b7-fe36-4437-9cb0-3790427fea30"), new Guid("a90aced3-abac-4f4d-a829-cd62b8f6031b"), 5, new Guid("66907595-84cf-40dd-bffe-a18657f3e5be"), "Miss", 5 },
                    { new Guid("4927c775-0f65-45db-b38a-3dbb60ba5d9b"), new Guid("a90aced3-abac-4f4d-a829-cd62b8f6031b"), 5, new Guid("427f7970-2958-4e8f-8ca5-0f8f32056dcc"), "Hit", 5 },
                    { new Guid("61bd0798-45d8-4713-99d1-306fceada1a1"), new Guid("a90aced3-abac-4f4d-a829-cd62b8f6031b"), 5, new Guid("427f7970-2958-4e8f-8ca5-0f8f32056dcc"), "Miss", 5 },
                    { new Guid("6d2c6fe7-503d-42e6-a1b3-626e71b04200"), new Guid("a90aced3-abac-4f4d-a829-cd62b8f6031b"), 4, new Guid("6e30641d-b794-4f1d-9f58-9016004e863b"), "Hit", 4 },
                    { new Guid("996d7a4d-44b9-439a-a382-110fa3a8c66a"), new Guid("779367e4-1d99-4df5-81d5-c57dfd415d6a"), 3, new Guid("6e30641d-b794-4f1d-9f58-9016004e863b"), "Miss", 3 },
                    { new Guid("dda6c334-8082-4637-9473-e72b332f74ed"), new Guid("7328505c-8170-4ff9-8126-60830d314e09"), 1, new Guid("6caeef94-7776-4818-a603-df5319e88f3a"), "Miss", 1 },
                    { new Guid("f74ab9ff-2191-47f4-8fe5-d5deaf0787e6"), new Guid("779367e4-1d99-4df5-81d5-c57dfd415d6a"), 2, new Guid("6caeef94-7776-4818-a603-df5319e88f3a"), "Hit", 2 }
                });

            migrationBuilder.InsertData(
                table: "tblShip",
                columns: new[] { "Id", "GameId", "IsSunk", "ShipTypeId", "UserId" },
                values: new object[,]
                {
                    { new Guid("3a247c19-0877-4e04-957c-0b790913a31c"), new Guid("6e30641d-b794-4f1d-9f58-9016004e863b"), false, new Guid("ae404ef3-350b-4538-a4d3-67d5db458414"), new Guid("779367e4-1d99-4df5-81d5-c57dfd415d6a") },
                    { new Guid("45750d81-6055-4b90-82a2-56a0b50ed246"), new Guid("6caeef94-7776-4818-a603-df5319e88f3a"), false, new Guid("561eb026-11b2-4cfc-a73b-f16d4ff9354c"), new Guid("7328505c-8170-4ff9-8126-60830d314e09") },
                    { new Guid("5fe7eff3-5b80-44f2-a732-2d651c701511"), new Guid("6caeef94-7776-4818-a603-df5319e88f3a"), false, new Guid("034e5215-c064-4a3e-90db-b65a88e1128f"), new Guid("7328505c-8170-4ff9-8126-60830d314e09") },
                    { new Guid("a128a728-be35-492f-a0d4-94012c03b7d5"), new Guid("427f7970-2958-4e8f-8ca5-0f8f32056dcc"), false, new Guid("ef862c04-d97a-4779-b65e-b1d291b338a5"), new Guid("a3a2e408-daa4-4ee8-8a71-9759c7492600") },
                    { new Guid("a8938baf-fe33-4cba-b0ed-d4a8ea471a88"), new Guid("6e30641d-b794-4f1d-9f58-9016004e863b"), false, new Guid("36f20cf6-c98c-4e39-a1cb-8648c75ebeb8"), new Guid("779367e4-1d99-4df5-81d5-c57dfd415d6a") },
                    { new Guid("be6c62f8-1119-4ead-b398-c96afefb7040"), new Guid("66907595-84cf-40dd-bffe-a18657f3e5be"), false, new Guid("08c1feb5-3873-4279-bf3e-ccb007226e8f"), new Guid("a90aced3-abac-4f4d-a829-cd62b8f6031b") }
                });

            migrationBuilder.InsertData(
                table: "tblShipCoordinate",
                columns: new[] { "Id", "ColCoord", "IsHit", "RowCoord", "ShipId" },
                values: new object[,]
                {
                    { new Guid("3fec6cfc-74f3-428a-bcff-85b2749585a6"), 1, false, 1, new Guid("45750d81-6055-4b90-82a2-56a0b50ed246") },
                    { new Guid("5d3d0c6e-5633-40d9-b28c-3273458049f7"), 5, false, 5, new Guid("5fe7eff3-5b80-44f2-a732-2d651c701511") },
                    { new Guid("5dff2e03-761b-4da0-9fb8-d6a6fa1cea85"), 2, false, 1, new Guid("3a247c19-0877-4e04-957c-0b790913a31c") },
                    { new Guid("85826554-c423-4f9c-ac7e-c643d1f7f097"), 2, false, 2, new Guid("a8938baf-fe33-4cba-b0ed-d4a8ea471a88") },
                    { new Guid("957a9c5c-78af-454f-b65c-7034a746c86a"), 4, false, 4, new Guid("a128a728-be35-492f-a0d4-94012c03b7d5") },
                    { new Guid("e99d2574-4626-4124-b930-1ba09dce1d10"), 3, false, 3, new Guid("be6c62f8-1119-4ead-b398-c96afefb7040") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblGame_User1Id",
                table: "tblGame",
                column: "User1Id");

            migrationBuilder.CreateIndex(
                name: "IX_tblGame_User2Id",
                table: "tblGame",
                column: "User2Id");

            migrationBuilder.CreateIndex(
                name: "IX_tblGame_WinnerId",
                table: "tblGame",
                column: "WinnerId");

            migrationBuilder.CreateIndex(
                name: "IX_tblMove_AttackUserId",
                table: "tblMove",
                column: "AttackUserId");

            migrationBuilder.CreateIndex(
                name: "IX_tblMove_GameId",
                table: "tblMove",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_tblShip_GameId",
                table: "tblShip",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_tblShip_ShipTypeId",
                table: "tblShip",
                column: "ShipTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblShip_UserId",
                table: "tblShip",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_tblShipCoordinate_ShipId",
                table: "tblShipCoordinate",
                column: "ShipId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblMove");

            migrationBuilder.DropTable(
                name: "tblShipCoordinate");

            migrationBuilder.DropTable(
                name: "tblShip");

            migrationBuilder.DropTable(
                name: "tblGame");

            migrationBuilder.DropTable(
                name: "tblShipType");

            migrationBuilder.DropTable(
                name: "tblUser");
        }
    }
}
