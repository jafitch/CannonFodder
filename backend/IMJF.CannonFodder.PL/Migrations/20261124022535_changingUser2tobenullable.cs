using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IMJF.CannonFodder.PL.Migrations
{
    /// <inheritdoc />
    public partial class changingUser2tobenullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AlterColumn<Guid>(
                name: "User2Id",
                table: "tblGame",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.InsertData(
                table: "tblShipType",
                columns: new[] { "Id", "Name", "Size" },
                values: new object[,]
                {
                    { new Guid("63d1a3cf-d1fa-4da3-b02a-01189760696a"), "Other", -1 },
                    { new Guid("bdc4fcb1-3a13-4540-9a76-79045888e28a"), "Iron Maiden", 4 },
                    { new Guid("bfa53e27-a40d-47fa-952f-21f11bf11644"), "Cutlass", 2 },
                    { new Guid("d3ce2953-e1b3-454d-a82e-8b2350afb8c0"), "Reaper", 3 },
                    { new Guid("d424d9a3-d5df-4136-a053-db4206f864fe"), "Sea Serpent", 3 },
                    { new Guid("ee5fc6e0-4f19-44eb-bde1-a1b66f4bead4"), "Dread Kraken", 5 }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[,]
                {
                    { new Guid("2d1d38f7-d45c-4948-ab15-17f6e3c951ee"), "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "imccurdie" },
                    { new Guid("4a28c1d1-808e-44e8-b55e-1ee7fbd7c4a0"), "k1qPsarxDzffHnPAnswhLcO4qwg=", "jfitch" },
                    { new Guid("760ec28a-052a-4448-b68b-03e56ce518d3"), "bmpvIIa7X+Xb/RfY1fUC1IdZg0s=", "Other" },
                    { new Guid("f19cfe61-cffb-434a-a5dc-f63342a7b6cc"), "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "bfoote" }
                });

            migrationBuilder.InsertData(
                table: "tblGame",
                columns: new[] { "Id", "EndedAt", "GameState", "StartedAt", "User1Id", "User1Turn", "User2Id", "WinnerId" },
                values: new object[,]
                {
                    { new Guid("4547e6bc-f7c2-4c55-b1df-c52a57fedbd1"), new DateTime(2023, 10, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), "Done", new DateTime(2023, 10, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new Guid("2d1d38f7-d45c-4948-ab15-17f6e3c951ee"), false, new Guid("f19cfe61-cffb-434a-a5dc-f63342a7b6cc"), null },
                    { new Guid("a7e6b805-8360-4340-8b27-7870a0f8bdf2"), null, "Joinable", new DateTime(2026, 11, 23, 20, 25, 34, 885, DateTimeKind.Local).AddTicks(2282), new Guid("4a28c1d1-808e-44e8-b55e-1ee7fbd7c4a0"), true, new Guid("2d1d38f7-d45c-4948-ab15-17f6e3c951ee"), null },
                    { new Guid("d514d6b3-e93c-426c-a9e8-6bc5b13a9cbd"), null, "Joinable", new DateTime(2026, 11, 23, 20, 25, 34, 894, DateTimeKind.Local).AddTicks(3401), new Guid("760ec28a-052a-4448-b68b-03e56ce518d3"), false, new Guid("4a28c1d1-808e-44e8-b55e-1ee7fbd7c4a0"), null },
                    { new Guid("d845a2df-110a-4dd0-96c0-593621aa403f"), null, "Joinable", new DateTime(2026, 11, 23, 20, 25, 34, 894, DateTimeKind.Local).AddTicks(3370), new Guid("f19cfe61-cffb-434a-a5dc-f63342a7b6cc"), true, new Guid("760ec28a-052a-4448-b68b-03e56ce518d3"), null }
                });

            migrationBuilder.InsertData(
                table: "tblMove",
                columns: new[] { "Id", "AttackUserId", "ColCoord", "GameId", "Result", "RowCoord" },
                values: new object[,]
                {
                    { new Guid("0711b804-6584-4727-9b63-e7ecde82fda3"), new Guid("f19cfe61-cffb-434a-a5dc-f63342a7b6cc"), 5, new Guid("d845a2df-110a-4dd0-96c0-593621aa403f"), "Miss", 5 },
                    { new Guid("0b5d4602-5c2d-4dbf-bade-b5969eeb17cc"), new Guid("2d1d38f7-d45c-4948-ab15-17f6e3c951ee"), 3, new Guid("4547e6bc-f7c2-4c55-b1df-c52a57fedbd1"), "Miss", 3 },
                    { new Guid("19ea1734-8322-4c8a-9eb9-b147e1d598d5"), new Guid("f19cfe61-cffb-434a-a5dc-f63342a7b6cc"), 4, new Guid("4547e6bc-f7c2-4c55-b1df-c52a57fedbd1"), "Hit", 4 },
                    { new Guid("59d23b15-0438-4ffd-8e1b-0ea993976f55"), new Guid("2d1d38f7-d45c-4948-ab15-17f6e3c951ee"), 2, new Guid("a7e6b805-8360-4340-8b27-7870a0f8bdf2"), "Hit", 2 },
                    { new Guid("8da885a1-dd28-4945-88e7-381ca5dbd804"), new Guid("f19cfe61-cffb-434a-a5dc-f63342a7b6cc"), 5, new Guid("d514d6b3-e93c-426c-a9e8-6bc5b13a9cbd"), "Miss", 5 },
                    { new Guid("96232c70-363a-4ebd-8de0-b43e6279627e"), new Guid("4a28c1d1-808e-44e8-b55e-1ee7fbd7c4a0"), 1, new Guid("a7e6b805-8360-4340-8b27-7870a0f8bdf2"), "Miss", 1 },
                    { new Guid("e524c2b6-c295-4738-ae43-d4d5e4efda91"), new Guid("f19cfe61-cffb-434a-a5dc-f63342a7b6cc"), 5, new Guid("d514d6b3-e93c-426c-a9e8-6bc5b13a9cbd"), "Hit", 5 }
                });

            migrationBuilder.InsertData(
                table: "tblShip",
                columns: new[] { "Id", "GameId", "IsSunk", "ShipTypeId", "UserId" },
                values: new object[,]
                {
                    { new Guid("0a1657ca-ccdc-48ce-9069-4e6ca81e4849"), new Guid("4547e6bc-f7c2-4c55-b1df-c52a57fedbd1"), false, new Guid("d424d9a3-d5df-4136-a053-db4206f864fe"), new Guid("2d1d38f7-d45c-4948-ab15-17f6e3c951ee") },
                    { new Guid("52e2b9a8-8377-410f-a399-08c23909f9f8"), new Guid("d845a2df-110a-4dd0-96c0-593621aa403f"), false, new Guid("d3ce2953-e1b3-454d-a82e-8b2350afb8c0"), new Guid("f19cfe61-cffb-434a-a5dc-f63342a7b6cc") },
                    { new Guid("58eb5899-a742-4569-86bf-3d4fc34a5c4e"), new Guid("a7e6b805-8360-4340-8b27-7870a0f8bdf2"), false, new Guid("bfa53e27-a40d-47fa-952f-21f11bf11644"), new Guid("4a28c1d1-808e-44e8-b55e-1ee7fbd7c4a0") },
                    { new Guid("a9493209-8bb7-40a3-8596-48993ed1132f"), new Guid("d514d6b3-e93c-426c-a9e8-6bc5b13a9cbd"), false, new Guid("bdc4fcb1-3a13-4540-9a76-79045888e28a"), new Guid("760ec28a-052a-4448-b68b-03e56ce518d3") },
                    { new Guid("ab4b3302-6176-4041-926a-2bd94a4c7d44"), new Guid("a7e6b805-8360-4340-8b27-7870a0f8bdf2"), false, new Guid("ee5fc6e0-4f19-44eb-bde1-a1b66f4bead4"), new Guid("4a28c1d1-808e-44e8-b55e-1ee7fbd7c4a0") },
                    { new Guid("f15ba567-9691-4574-87f8-82a6506c4355"), new Guid("4547e6bc-f7c2-4c55-b1df-c52a57fedbd1"), false, new Guid("63d1a3cf-d1fa-4da3-b02a-01189760696a"), new Guid("2d1d38f7-d45c-4948-ab15-17f6e3c951ee") }
                });

            migrationBuilder.InsertData(
                table: "tblShipCoordinate",
                columns: new[] { "Id", "ColCoord", "IsHit", "RowCoord", "ShipId" },
                values: new object[,]
                {
                    { new Guid("0142060b-6154-483f-bfa4-9c784d407419"), 5, false, 5, new Guid("ab4b3302-6176-4041-926a-2bd94a4c7d44") },
                    { new Guid("2684114a-0ae1-4c7f-b49b-aecd03d6c75f"), 2, false, 2, new Guid("0a1657ca-ccdc-48ce-9069-4e6ca81e4849") },
                    { new Guid("83713895-df56-4024-a94c-d09676829a21"), 4, false, 4, new Guid("a9493209-8bb7-40a3-8596-48993ed1132f") },
                    { new Guid("9e2005f2-26b8-45e5-987c-ecefaac974c8"), 2, false, 1, new Guid("f15ba567-9691-4574-87f8-82a6506c4355") },
                    { new Guid("de2c655b-47fd-4a2f-a0a9-deaa5b20a8b6"), 3, false, 3, new Guid("52e2b9a8-8377-410f-a399-08c23909f9f8") },
                    { new Guid("f591859d-8b3a-4489-a23e-2e33f11465d7"), 1, false, 1, new Guid("58eb5899-a742-4569-86bf-3d4fc34a5c4e") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("0711b804-6584-4727-9b63-e7ecde82fda3"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("0b5d4602-5c2d-4dbf-bade-b5969eeb17cc"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("19ea1734-8322-4c8a-9eb9-b147e1d598d5"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("59d23b15-0438-4ffd-8e1b-0ea993976f55"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("8da885a1-dd28-4945-88e7-381ca5dbd804"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("96232c70-363a-4ebd-8de0-b43e6279627e"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("e524c2b6-c295-4738-ae43-d4d5e4efda91"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("0142060b-6154-483f-bfa4-9c784d407419"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("2684114a-0ae1-4c7f-b49b-aecd03d6c75f"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("83713895-df56-4024-a94c-d09676829a21"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("9e2005f2-26b8-45e5-987c-ecefaac974c8"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("de2c655b-47fd-4a2f-a0a9-deaa5b20a8b6"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("f591859d-8b3a-4489-a23e-2e33f11465d7"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("0a1657ca-ccdc-48ce-9069-4e6ca81e4849"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("52e2b9a8-8377-410f-a399-08c23909f9f8"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("58eb5899-a742-4569-86bf-3d4fc34a5c4e"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("a9493209-8bb7-40a3-8596-48993ed1132f"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("ab4b3302-6176-4041-926a-2bd94a4c7d44"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("f15ba567-9691-4574-87f8-82a6506c4355"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("4547e6bc-f7c2-4c55-b1df-c52a57fedbd1"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("a7e6b805-8360-4340-8b27-7870a0f8bdf2"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("d514d6b3-e93c-426c-a9e8-6bc5b13a9cbd"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("d845a2df-110a-4dd0-96c0-593621aa403f"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("63d1a3cf-d1fa-4da3-b02a-01189760696a"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("bdc4fcb1-3a13-4540-9a76-79045888e28a"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("bfa53e27-a40d-47fa-952f-21f11bf11644"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("d3ce2953-e1b3-454d-a82e-8b2350afb8c0"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("d424d9a3-d5df-4136-a053-db4206f864fe"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("ee5fc6e0-4f19-44eb-bde1-a1b66f4bead4"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("2d1d38f7-d45c-4948-ab15-17f6e3c951ee"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("4a28c1d1-808e-44e8-b55e-1ee7fbd7c4a0"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("760ec28a-052a-4448-b68b-03e56ce518d3"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("f19cfe61-cffb-434a-a5dc-f63342a7b6cc"));

            migrationBuilder.AlterColumn<Guid>(
                name: "User2Id",
                table: "tblGame",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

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
        }
    }
}
