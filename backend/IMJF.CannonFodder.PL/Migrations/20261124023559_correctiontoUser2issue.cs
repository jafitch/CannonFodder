using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IMJF.CannonFodder.PL.Migrations
{
    /// <inheritdoc />
    public partial class correctiontoUser2issue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.InsertData(
                table: "tblShipType",
                columns: new[] { "Id", "Name", "Size" },
                values: new object[,]
                {
                    { new Guid("0237f006-714f-4ad0-aa18-1d9308240d22"), "Dread Kraken", 5 },
                    { new Guid("1ff1c836-22e6-4442-9304-ea1bab9a50ba"), "Cutlass", 2 },
                    { new Guid("692d3b9c-3778-41c7-ab44-833752996f87"), "Iron Maiden", 4 },
                    { new Guid("90f713a4-5d8b-4aec-9c20-a1232b526dbd"), "Reaper", 3 },
                    { new Guid("9f30b80c-616d-4e44-afbf-027ebafc33d8"), "Sea Serpent", 3 },
                    { new Guid("b905bb7f-634c-4695-b651-cf238109ae05"), "Other", -1 }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[,]
                {
                    { new Guid("07019454-6efa-4baa-ab00-47d2cc7b7d4c"), "bmpvIIa7X+Xb/RfY1fUC1IdZg0s=", "Other" },
                    { new Guid("478cffe5-ec67-4881-983c-f58707e3e8b3"), "k1qPsarxDzffHnPAnswhLcO4qwg=", "jfitch" },
                    { new Guid("92d0e9d3-feca-4f5d-b846-6a9ecab43d34"), "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "bfoote" },
                    { new Guid("dc4e7885-ef4f-424f-867b-8d4d533ab237"), "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "imccurdie" }
                });

            migrationBuilder.InsertData(
                table: "tblGame",
                columns: new[] { "Id", "EndedAt", "GameState", "StartedAt", "User1Id", "User1Turn", "User2Id", "WinnerId" },
                values: new object[,]
                {
                    { new Guid("890d45a7-7f2a-4bc1-b5e8-c69613cca218"), new DateTime(2023, 10, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), "Done", new DateTime(2023, 10, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new Guid("dc4e7885-ef4f-424f-867b-8d4d533ab237"), false, new Guid("92d0e9d3-feca-4f5d-b846-6a9ecab43d34"), null },
                    { new Guid("b532b14d-1817-46ab-bf12-f430a0fbbaf4"), null, "In Progress", new DateTime(2026, 11, 23, 20, 35, 58, 559, DateTimeKind.Local).AddTicks(3712), new Guid("07019454-6efa-4baa-ab00-47d2cc7b7d4c"), false, new Guid("478cffe5-ec67-4881-983c-f58707e3e8b3"), null },
                    { new Guid("e9ffdc91-66bd-4030-9bab-c44e8f891542"), null, "Joinable", new DateTime(2026, 11, 23, 20, 35, 58, 549, DateTimeKind.Local).AddTicks(8930), new Guid("478cffe5-ec67-4881-983c-f58707e3e8b3"), true, null, null },
                    { new Guid("ed3dcc18-4adf-4cd4-b1a9-139730577f37"), null, "In Progress", new DateTime(2026, 11, 23, 20, 35, 58, 559, DateTimeKind.Local).AddTicks(3673), new Guid("92d0e9d3-feca-4f5d-b846-6a9ecab43d34"), true, new Guid("07019454-6efa-4baa-ab00-47d2cc7b7d4c"), null }
                });

            migrationBuilder.InsertData(
                table: "tblMove",
                columns: new[] { "Id", "AttackUserId", "ColCoord", "GameId", "Result", "RowCoord" },
                values: new object[,]
                {
                    { new Guid("05014c68-a140-40fe-8c72-3305c83e2926"), new Guid("92d0e9d3-feca-4f5d-b846-6a9ecab43d34"), 4, new Guid("890d45a7-7f2a-4bc1-b5e8-c69613cca218"), "Hit", 4 },
                    { new Guid("6bbb5177-310c-45d2-8066-1df03de6c377"), new Guid("478cffe5-ec67-4881-983c-f58707e3e8b3"), 1, new Guid("e9ffdc91-66bd-4030-9bab-c44e8f891542"), "Miss", 1 },
                    { new Guid("800b02ac-337c-4f00-a779-bef00fd338fb"), new Guid("dc4e7885-ef4f-424f-867b-8d4d533ab237"), 3, new Guid("890d45a7-7f2a-4bc1-b5e8-c69613cca218"), "Miss", 3 },
                    { new Guid("9c9cf5ab-07f7-4978-8e2d-a08e132e451d"), new Guid("dc4e7885-ef4f-424f-867b-8d4d533ab237"), 2, new Guid("e9ffdc91-66bd-4030-9bab-c44e8f891542"), "Hit", 2 },
                    { new Guid("ab4d9a5a-8cbf-4d90-bd86-4b00c71b2cdd"), new Guid("92d0e9d3-feca-4f5d-b846-6a9ecab43d34"), 5, new Guid("b532b14d-1817-46ab-bf12-f430a0fbbaf4"), "Miss", 5 },
                    { new Guid("bf77d844-dcc9-4e4e-bd5f-7b7c5ce8835a"), new Guid("92d0e9d3-feca-4f5d-b846-6a9ecab43d34"), 5, new Guid("b532b14d-1817-46ab-bf12-f430a0fbbaf4"), "Hit", 5 },
                    { new Guid("c1b95bfc-3572-4746-b0fc-dd48876ece7d"), new Guid("92d0e9d3-feca-4f5d-b846-6a9ecab43d34"), 5, new Guid("ed3dcc18-4adf-4cd4-b1a9-139730577f37"), "Miss", 5 }
                });

            migrationBuilder.InsertData(
                table: "tblShip",
                columns: new[] { "Id", "GameId", "IsSunk", "ShipTypeId", "UserId" },
                values: new object[,]
                {
                    { new Guid("04e0b565-ceec-4474-8bf9-da9a6fa2c4e6"), new Guid("e9ffdc91-66bd-4030-9bab-c44e8f891542"), false, new Guid("1ff1c836-22e6-4442-9304-ea1bab9a50ba"), new Guid("478cffe5-ec67-4881-983c-f58707e3e8b3") },
                    { new Guid("5df52405-9393-4901-86b9-25da709bf94d"), new Guid("b532b14d-1817-46ab-bf12-f430a0fbbaf4"), false, new Guid("692d3b9c-3778-41c7-ab44-833752996f87"), new Guid("07019454-6efa-4baa-ab00-47d2cc7b7d4c") },
                    { new Guid("635bed2d-ccc3-4558-a813-a16a750b69ff"), new Guid("ed3dcc18-4adf-4cd4-b1a9-139730577f37"), false, new Guid("90f713a4-5d8b-4aec-9c20-a1232b526dbd"), new Guid("92d0e9d3-feca-4f5d-b846-6a9ecab43d34") },
                    { new Guid("64d963a1-1f3d-4b94-b788-b12af3d89ed6"), new Guid("e9ffdc91-66bd-4030-9bab-c44e8f891542"), false, new Guid("0237f006-714f-4ad0-aa18-1d9308240d22"), new Guid("478cffe5-ec67-4881-983c-f58707e3e8b3") },
                    { new Guid("666c1fc3-eaba-424e-953e-37aaaa4d0fe1"), new Guid("890d45a7-7f2a-4bc1-b5e8-c69613cca218"), false, new Guid("b905bb7f-634c-4695-b651-cf238109ae05"), new Guid("dc4e7885-ef4f-424f-867b-8d4d533ab237") },
                    { new Guid("6da2a1ff-aa97-43c4-b18d-71a7fcee1e78"), new Guid("890d45a7-7f2a-4bc1-b5e8-c69613cca218"), false, new Guid("9f30b80c-616d-4e44-afbf-027ebafc33d8"), new Guid("dc4e7885-ef4f-424f-867b-8d4d533ab237") }
                });

            migrationBuilder.InsertData(
                table: "tblShipCoordinate",
                columns: new[] { "Id", "ColCoord", "IsHit", "RowCoord", "ShipId" },
                values: new object[,]
                {
                    { new Guid("2715303b-71dc-428c-9d47-6fc623f986f6"), 5, false, 5, new Guid("64d963a1-1f3d-4b94-b788-b12af3d89ed6") },
                    { new Guid("44c32d65-a603-45cb-99f9-ac0c471a1847"), 1, false, 1, new Guid("04e0b565-ceec-4474-8bf9-da9a6fa2c4e6") },
                    { new Guid("45dad5c8-6980-4d34-b92b-e2d24ee2e7b6"), 2, false, 2, new Guid("6da2a1ff-aa97-43c4-b18d-71a7fcee1e78") },
                    { new Guid("7077f8ea-63fa-4e5c-9c2d-94ceab5a49f0"), 4, false, 4, new Guid("5df52405-9393-4901-86b9-25da709bf94d") },
                    { new Guid("863bd3f7-65a9-4221-86cd-b2506f5884a5"), 2, false, 1, new Guid("666c1fc3-eaba-424e-953e-37aaaa4d0fe1") },
                    { new Guid("f59029aa-fb94-4a73-b4b4-32c949ba30c4"), 3, false, 3, new Guid("635bed2d-ccc3-4558-a813-a16a750b69ff") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("05014c68-a140-40fe-8c72-3305c83e2926"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("6bbb5177-310c-45d2-8066-1df03de6c377"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("800b02ac-337c-4f00-a779-bef00fd338fb"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("9c9cf5ab-07f7-4978-8e2d-a08e132e451d"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("ab4d9a5a-8cbf-4d90-bd86-4b00c71b2cdd"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("bf77d844-dcc9-4e4e-bd5f-7b7c5ce8835a"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("c1b95bfc-3572-4746-b0fc-dd48876ece7d"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("2715303b-71dc-428c-9d47-6fc623f986f6"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("44c32d65-a603-45cb-99f9-ac0c471a1847"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("45dad5c8-6980-4d34-b92b-e2d24ee2e7b6"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("7077f8ea-63fa-4e5c-9c2d-94ceab5a49f0"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("863bd3f7-65a9-4221-86cd-b2506f5884a5"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("f59029aa-fb94-4a73-b4b4-32c949ba30c4"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("04e0b565-ceec-4474-8bf9-da9a6fa2c4e6"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("5df52405-9393-4901-86b9-25da709bf94d"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("635bed2d-ccc3-4558-a813-a16a750b69ff"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("64d963a1-1f3d-4b94-b788-b12af3d89ed6"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("666c1fc3-eaba-424e-953e-37aaaa4d0fe1"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("6da2a1ff-aa97-43c4-b18d-71a7fcee1e78"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("890d45a7-7f2a-4bc1-b5e8-c69613cca218"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("b532b14d-1817-46ab-bf12-f430a0fbbaf4"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("e9ffdc91-66bd-4030-9bab-c44e8f891542"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("ed3dcc18-4adf-4cd4-b1a9-139730577f37"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("0237f006-714f-4ad0-aa18-1d9308240d22"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("1ff1c836-22e6-4442-9304-ea1bab9a50ba"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("692d3b9c-3778-41c7-ab44-833752996f87"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("90f713a4-5d8b-4aec-9c20-a1232b526dbd"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("9f30b80c-616d-4e44-afbf-027ebafc33d8"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("b905bb7f-634c-4695-b651-cf238109ae05"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("07019454-6efa-4baa-ab00-47d2cc7b7d4c"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("478cffe5-ec67-4881-983c-f58707e3e8b3"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("92d0e9d3-feca-4f5d-b846-6a9ecab43d34"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("dc4e7885-ef4f-424f-867b-8d4d533ab237"));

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
    }
}
