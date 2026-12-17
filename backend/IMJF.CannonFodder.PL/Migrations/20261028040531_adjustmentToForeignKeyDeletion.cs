using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IMJF.CannonFodder.PL.Migrations
{
    /// <inheritdoc />
    public partial class adjustmentToForeignKeyDeletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblMove_tblGame_GameId",
                table: "tblMove");

            migrationBuilder.DropForeignKey(
                name: "FK_tblShip_tblGame_GameId",
                table: "tblShip");

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("13e028b7-fe36-4437-9cb0-3790427fea30"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("4927c775-0f65-45db-b38a-3dbb60ba5d9b"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("61bd0798-45d8-4713-99d1-306fceada1a1"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("6d2c6fe7-503d-42e6-a1b3-626e71b04200"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("996d7a4d-44b9-439a-a382-110fa3a8c66a"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("dda6c334-8082-4637-9473-e72b332f74ed"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("f74ab9ff-2191-47f4-8fe5-d5deaf0787e6"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("3fec6cfc-74f3-428a-bcff-85b2749585a6"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("5d3d0c6e-5633-40d9-b28c-3273458049f7"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("5dff2e03-761b-4da0-9fb8-d6a6fa1cea85"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("85826554-c423-4f9c-ac7e-c643d1f7f097"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("957a9c5c-78af-454f-b65c-7034a746c86a"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("e99d2574-4626-4124-b930-1ba09dce1d10"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("3a247c19-0877-4e04-957c-0b790913a31c"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("45750d81-6055-4b90-82a2-56a0b50ed246"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("5fe7eff3-5b80-44f2-a732-2d651c701511"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("a128a728-be35-492f-a0d4-94012c03b7d5"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("a8938baf-fe33-4cba-b0ed-d4a8ea471a88"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("be6c62f8-1119-4ead-b398-c96afefb7040"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("427f7970-2958-4e8f-8ca5-0f8f32056dcc"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("66907595-84cf-40dd-bffe-a18657f3e5be"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("6caeef94-7776-4818-a603-df5319e88f3a"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("6e30641d-b794-4f1d-9f58-9016004e863b"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("034e5215-c064-4a3e-90db-b65a88e1128f"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("08c1feb5-3873-4279-bf3e-ccb007226e8f"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("36f20cf6-c98c-4e39-a1cb-8648c75ebeb8"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("561eb026-11b2-4cfc-a73b-f16d4ff9354c"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("ae404ef3-350b-4538-a4d3-67d5db458414"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("ef862c04-d97a-4779-b65e-b1d291b338a5"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("7328505c-8170-4ff9-8126-60830d314e09"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("779367e4-1d99-4df5-81d5-c57dfd415d6a"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("a3a2e408-daa4-4ee8-8a71-9759c7492600"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("a90aced3-abac-4f4d-a829-cd62b8f6031b"));

            migrationBuilder.InsertData(
                table: "tblShipType",
                columns: new[] { "Id", "Name", "Size" },
                values: new object[,]
                {
                    { new Guid("0ebc165d-4f11-4964-aa25-5b5f3ab6dee7"), "Sea Serpent", 3 },
                    { new Guid("7bd772ce-9244-4b5d-b32f-807ffe88a757"), "Dread Kraken", 5 },
                    { new Guid("7e5f76e1-6a1a-4406-b308-523d8c24a3c0"), "Iron Maiden", 4 },
                    { new Guid("b8cd543f-62c7-4123-b7bc-219fefeb1aef"), "Cutlass", 2 },
                    { new Guid("caf2cb29-c15f-4d84-9351-c56cd06ebff4"), "Reaper", 3 },
                    { new Guid("f93519fe-6ccc-4a34-9224-954c7beae33e"), "Other", -1 }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[,]
                {
                    { new Guid("345aeb15-3885-4a20-92ee-186e2c2cb2ba"), "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "imccurdie" },
                    { new Guid("5fb56c6e-772e-4d03-aab4-6b3ea084e29c"), "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "bfoote" },
                    { new Guid("6b4db30b-400b-4986-addc-474cf4abe389"), "k1qPsarxDzffHnPAnswhLcO4qwg=", "jfitch" },
                    { new Guid("dc597ac4-bbc0-4972-afe8-7b7fcb44055f"), "bmpvIIa7X+Xb/RfY1fUC1IdZg0s=", "Other" }
                });

            migrationBuilder.InsertData(
                table: "tblGame",
                columns: new[] { "Id", "EndedAt", "GameState", "StartedAt", "User1Id", "User1Turn", "User2Id", "WinnerId" },
                values: new object[,]
                {
                    { new Guid("267683d0-90ca-4bf4-b267-89ac30696dad"), new DateTime(2023, 10, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), "Done", new DateTime(2023, 10, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new Guid("345aeb15-3885-4a20-92ee-186e2c2cb2ba"), false, new Guid("5fb56c6e-772e-4d03-aab4-6b3ea084e29c"), null },
                    { new Guid("7720a7e9-2f14-474c-9d68-2a54467591e2"), null, "In Progress", new DateTime(2026, 10, 27, 23, 5, 30, 784, DateTimeKind.Local).AddTicks(4474), new Guid("dc597ac4-bbc0-4972-afe8-7b7fcb44055f"), false, new Guid("6b4db30b-400b-4986-addc-474cf4abe389"), null },
                    { new Guid("8cbde2b3-dbab-447d-9b8a-ca019b6118eb"), null, "In Progress", new DateTime(2026, 10, 27, 23, 5, 30, 784, DateTimeKind.Local).AddTicks(4398), new Guid("5fb56c6e-772e-4d03-aab4-6b3ea084e29c"), true, new Guid("dc597ac4-bbc0-4972-afe8-7b7fcb44055f"), null },
                    { new Guid("cbb98a54-bb3c-40d6-921d-e943ba745f87"), null, "In Progress", new DateTime(2026, 10, 27, 23, 5, 30, 775, DateTimeKind.Local).AddTicks(531), new Guid("6b4db30b-400b-4986-addc-474cf4abe389"), true, new Guid("345aeb15-3885-4a20-92ee-186e2c2cb2ba"), null }
                });

            migrationBuilder.InsertData(
                table: "tblMove",
                columns: new[] { "Id", "AttackUserId", "ColCoord", "GameId", "Result", "RowCoord" },
                values: new object[,]
                {
                    { new Guid("1516dabe-22d1-46f4-a54e-81674a3def3a"), new Guid("5fb56c6e-772e-4d03-aab4-6b3ea084e29c"), 5, new Guid("7720a7e9-2f14-474c-9d68-2a54467591e2"), "Hit", 5 },
                    { new Guid("5299d3c8-9ada-4ea6-baad-d0206cc18c90"), new Guid("6b4db30b-400b-4986-addc-474cf4abe389"), 1, new Guid("cbb98a54-bb3c-40d6-921d-e943ba745f87"), "Miss", 1 },
                    { new Guid("a35b5ba3-206d-4226-9566-5979fb67ebbc"), new Guid("5fb56c6e-772e-4d03-aab4-6b3ea084e29c"), 4, new Guid("267683d0-90ca-4bf4-b267-89ac30696dad"), "Hit", 4 },
                    { new Guid("a79ba873-cd5c-4fb0-a18b-1d8b450e7f06"), new Guid("5fb56c6e-772e-4d03-aab4-6b3ea084e29c"), 5, new Guid("8cbde2b3-dbab-447d-9b8a-ca019b6118eb"), "Miss", 5 },
                    { new Guid("b18f2433-0ca7-494d-990f-70668748badb"), new Guid("345aeb15-3885-4a20-92ee-186e2c2cb2ba"), 3, new Guid("267683d0-90ca-4bf4-b267-89ac30696dad"), "Miss", 3 },
                    { new Guid("beb9d8f2-d99e-4f2c-893e-a20e69de78cd"), new Guid("5fb56c6e-772e-4d03-aab4-6b3ea084e29c"), 5, new Guid("7720a7e9-2f14-474c-9d68-2a54467591e2"), "Miss", 5 },
                    { new Guid("c34aa1ca-9ef1-49e3-8401-690774a41dcd"), new Guid("345aeb15-3885-4a20-92ee-186e2c2cb2ba"), 2, new Guid("cbb98a54-bb3c-40d6-921d-e943ba745f87"), "Hit", 2 }
                });

            migrationBuilder.InsertData(
                table: "tblShip",
                columns: new[] { "Id", "GameId", "IsSunk", "ShipTypeId", "UserId" },
                values: new object[,]
                {
                    { new Guid("007a242c-5ca8-42ef-9277-230fce8746ae"), new Guid("cbb98a54-bb3c-40d6-921d-e943ba745f87"), false, new Guid("b8cd543f-62c7-4123-b7bc-219fefeb1aef"), new Guid("6b4db30b-400b-4986-addc-474cf4abe389") },
                    { new Guid("1b3cfaac-44a0-468d-ad8b-d868a1f6363f"), new Guid("267683d0-90ca-4bf4-b267-89ac30696dad"), false, new Guid("f93519fe-6ccc-4a34-9224-954c7beae33e"), new Guid("345aeb15-3885-4a20-92ee-186e2c2cb2ba") },
                    { new Guid("2ec4e19b-8275-4f28-850d-08c9015194d7"), new Guid("267683d0-90ca-4bf4-b267-89ac30696dad"), false, new Guid("0ebc165d-4f11-4964-aa25-5b5f3ab6dee7"), new Guid("345aeb15-3885-4a20-92ee-186e2c2cb2ba") },
                    { new Guid("3f4230f0-6518-43b7-a723-2406c8e45f7e"), new Guid("7720a7e9-2f14-474c-9d68-2a54467591e2"), false, new Guid("7e5f76e1-6a1a-4406-b308-523d8c24a3c0"), new Guid("dc597ac4-bbc0-4972-afe8-7b7fcb44055f") },
                    { new Guid("c7954522-25e4-4be9-a1bc-4425b473c459"), new Guid("cbb98a54-bb3c-40d6-921d-e943ba745f87"), false, new Guid("7bd772ce-9244-4b5d-b32f-807ffe88a757"), new Guid("6b4db30b-400b-4986-addc-474cf4abe389") },
                    { new Guid("edb37916-3a4a-4ae7-86f3-563261e51988"), new Guid("8cbde2b3-dbab-447d-9b8a-ca019b6118eb"), false, new Guid("caf2cb29-c15f-4d84-9351-c56cd06ebff4"), new Guid("5fb56c6e-772e-4d03-aab4-6b3ea084e29c") }
                });

            migrationBuilder.InsertData(
                table: "tblShipCoordinate",
                columns: new[] { "Id", "ColCoord", "IsHit", "RowCoord", "ShipId" },
                values: new object[,]
                {
                    { new Guid("0826b46c-73a8-4789-996a-93b5c088d688"), 2, false, 1, new Guid("1b3cfaac-44a0-468d-ad8b-d868a1f6363f") },
                    { new Guid("5032f7b0-6b0e-4be1-a538-ab016de31664"), 4, false, 4, new Guid("3f4230f0-6518-43b7-a723-2406c8e45f7e") },
                    { new Guid("b9e6cb4e-d17b-4584-b85e-27fecd783594"), 5, false, 5, new Guid("c7954522-25e4-4be9-a1bc-4425b473c459") },
                    { new Guid("d19bc868-bf46-4c67-98a2-c7ad75db4836"), 3, false, 3, new Guid("edb37916-3a4a-4ae7-86f3-563261e51988") },
                    { new Guid("dd077220-564f-4d0c-9d56-c6012553ad31"), 2, false, 2, new Guid("2ec4e19b-8275-4f28-850d-08c9015194d7") },
                    { new Guid("efd3c0f0-1fed-4233-ab01-13838977dddf"), 1, false, 1, new Guid("007a242c-5ca8-42ef-9277-230fce8746ae") }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_tblMove_tblGame_GameId",
                table: "tblMove",
                column: "GameId",
                principalTable: "tblGame",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblShip_tblGame_GameId",
                table: "tblShip",
                column: "GameId",
                principalTable: "tblGame",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblMove_tblGame_GameId",
                table: "tblMove");

            migrationBuilder.DropForeignKey(
                name: "FK_tblShip_tblGame_GameId",
                table: "tblShip");

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("1516dabe-22d1-46f4-a54e-81674a3def3a"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("5299d3c8-9ada-4ea6-baad-d0206cc18c90"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("a35b5ba3-206d-4226-9566-5979fb67ebbc"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("a79ba873-cd5c-4fb0-a18b-1d8b450e7f06"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("b18f2433-0ca7-494d-990f-70668748badb"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("beb9d8f2-d99e-4f2c-893e-a20e69de78cd"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("c34aa1ca-9ef1-49e3-8401-690774a41dcd"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("0826b46c-73a8-4789-996a-93b5c088d688"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("5032f7b0-6b0e-4be1-a538-ab016de31664"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("b9e6cb4e-d17b-4584-b85e-27fecd783594"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("d19bc868-bf46-4c67-98a2-c7ad75db4836"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("dd077220-564f-4d0c-9d56-c6012553ad31"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("efd3c0f0-1fed-4233-ab01-13838977dddf"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("007a242c-5ca8-42ef-9277-230fce8746ae"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("1b3cfaac-44a0-468d-ad8b-d868a1f6363f"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("2ec4e19b-8275-4f28-850d-08c9015194d7"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("3f4230f0-6518-43b7-a723-2406c8e45f7e"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("c7954522-25e4-4be9-a1bc-4425b473c459"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("edb37916-3a4a-4ae7-86f3-563261e51988"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("267683d0-90ca-4bf4-b267-89ac30696dad"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("7720a7e9-2f14-474c-9d68-2a54467591e2"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("8cbde2b3-dbab-447d-9b8a-ca019b6118eb"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("cbb98a54-bb3c-40d6-921d-e943ba745f87"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("0ebc165d-4f11-4964-aa25-5b5f3ab6dee7"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("7bd772ce-9244-4b5d-b32f-807ffe88a757"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("7e5f76e1-6a1a-4406-b308-523d8c24a3c0"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("b8cd543f-62c7-4123-b7bc-219fefeb1aef"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("caf2cb29-c15f-4d84-9351-c56cd06ebff4"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("f93519fe-6ccc-4a34-9224-954c7beae33e"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("345aeb15-3885-4a20-92ee-186e2c2cb2ba"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("5fb56c6e-772e-4d03-aab4-6b3ea084e29c"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("6b4db30b-400b-4986-addc-474cf4abe389"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("dc597ac4-bbc0-4972-afe8-7b7fcb44055f"));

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

            migrationBuilder.AddForeignKey(
                name: "FK_tblMove_tblGame_GameId",
                table: "tblMove",
                column: "GameId",
                principalTable: "tblGame",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_tblShip_tblGame_GameId",
                table: "tblShip",
                column: "GameId",
                principalTable: "tblGame",
                principalColumn: "Id");
        }
    }
}
