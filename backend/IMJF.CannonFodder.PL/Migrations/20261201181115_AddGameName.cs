using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IMJF.CannonFodder.PL.Migrations
{
    /// <inheritdoc />
    public partial class AddGameName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<string>(
                name: "GameName",
                table: "tblGame",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "tblShipType",
                columns: new[] { "Id", "Name", "Size" },
                values: new object[,]
                {
                    { new Guid("1558b67c-5a96-4c17-b02b-1b5e99e6ea10"), "Reaper", 3 },
                    { new Guid("1c61c164-e173-4095-9f78-d34ec5d00773"), "Iron Maiden", 4 },
                    { new Guid("3a3ac8d7-648e-4b98-86f5-4b4744bb8594"), "Cutlass", 2 },
                    { new Guid("784b06d2-3c95-43a9-a205-3fd32447c76b"), "Dread Kraken", 5 },
                    { new Guid("855460ea-b426-4889-91ea-815062120dca"), "Other", -1 },
                    { new Guid("f02d43ea-d91c-4e05-8b07-73e514bf4227"), "Sea Serpent", 3 }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[,]
                {
                    { new Guid("3be9ff9f-b5d9-4d84-babc-f6d63b6325d2"), "bmpvIIa7X+Xb/RfY1fUC1IdZg0s=", "Other" },
                    { new Guid("94b85437-9a05-4e5f-b358-bc5399b13e5f"), "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "bfoote" },
                    { new Guid("c8900e68-e676-4459-a7a7-412f62e21a90"), "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "imccurdie" },
                    { new Guid("e7dc9abe-cf4b-4f31-aa03-2f20914cbb04"), "k1qPsarxDzffHnPAnswhLcO4qwg=", "jfitch" }
                });

            migrationBuilder.InsertData(
                table: "tblGame",
                columns: new[] { "Id", "EndedAt", "GameName", "GameState", "StartedAt", "User1Id", "User1Turn", "User2Id", "WinnerId" },
                values: new object[,]
                {
                    { new Guid("66e3e11b-857b-4df5-abab-1501a0277670"), null, "One More Game", "In Progress", new DateTime(2026, 12, 1, 12, 11, 14, 431, DateTimeKind.Local).AddTicks(3593), new Guid("3be9ff9f-b5d9-4d84-babc-f6d63b6325d2"), false, new Guid("e7dc9abe-cf4b-4f31-aa03-2f20914cbb04"), null },
                    { new Guid("6b3e4e36-f99f-4f44-bf85-8066cb1e4298"), new DateTime(2023, 10, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), "Another Game", "Done", new DateTime(2023, 10, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c8900e68-e676-4459-a7a7-412f62e21a90"), false, new Guid("94b85437-9a05-4e5f-b358-bc5399b13e5f"), null },
                    { new Guid("a6faf75a-f5d7-4c81-b27c-7a5d3541e376"), null, "Sample Game", "Joinable", new DateTime(2026, 12, 1, 12, 11, 14, 420, DateTimeKind.Local).AddTicks(256), new Guid("e7dc9abe-cf4b-4f31-aa03-2f20914cbb04"), true, null, null },
                    { new Guid("ad68a87e-2ce2-4552-8f83-ecacbde41e19"), null, "Yet Another Game", "In Progress", new DateTime(2026, 12, 1, 12, 11, 14, 431, DateTimeKind.Local).AddTicks(3528), new Guid("94b85437-9a05-4e5f-b358-bc5399b13e5f"), true, new Guid("3be9ff9f-b5d9-4d84-babc-f6d63b6325d2"), null }
                });

            migrationBuilder.InsertData(
                table: "tblMove",
                columns: new[] { "Id", "AttackUserId", "ColCoord", "GameId", "Result", "RowCoord" },
                values: new object[,]
                {
                    { new Guid("117f7bcb-835a-4480-9996-9f1b372cd69e"), new Guid("c8900e68-e676-4459-a7a7-412f62e21a90"), 3, new Guid("6b3e4e36-f99f-4f44-bf85-8066cb1e4298"), "Miss", 3 },
                    { new Guid("234721a6-59c8-4119-bb0f-5403f666db80"), new Guid("c8900e68-e676-4459-a7a7-412f62e21a90"), 2, new Guid("a6faf75a-f5d7-4c81-b27c-7a5d3541e376"), "Hit", 2 },
                    { new Guid("36833373-dc2c-4f8f-8c9d-59f4a754878e"), new Guid("94b85437-9a05-4e5f-b358-bc5399b13e5f"), 4, new Guid("6b3e4e36-f99f-4f44-bf85-8066cb1e4298"), "Hit", 4 },
                    { new Guid("88c1a46c-226f-4bca-ba83-851e1f38e6ff"), new Guid("94b85437-9a05-4e5f-b358-bc5399b13e5f"), 5, new Guid("ad68a87e-2ce2-4552-8f83-ecacbde41e19"), "Miss", 5 },
                    { new Guid("b9461b53-c499-4069-a967-99db1fed7e85"), new Guid("94b85437-9a05-4e5f-b358-bc5399b13e5f"), 5, new Guid("66e3e11b-857b-4df5-abab-1501a0277670"), "Hit", 5 },
                    { new Guid("c8eb80a0-e80d-45ed-a61e-23b6ee9dd6cb"), new Guid("e7dc9abe-cf4b-4f31-aa03-2f20914cbb04"), 1, new Guid("a6faf75a-f5d7-4c81-b27c-7a5d3541e376"), "Miss", 1 },
                    { new Guid("cb0606a6-8786-4d6d-b578-2e298c7fdc19"), new Guid("94b85437-9a05-4e5f-b358-bc5399b13e5f"), 5, new Guid("66e3e11b-857b-4df5-abab-1501a0277670"), "Miss", 5 }
                });

            migrationBuilder.InsertData(
                table: "tblShip",
                columns: new[] { "Id", "GameId", "IsSunk", "ShipTypeId", "UserId" },
                values: new object[,]
                {
                    { new Guid("183f7aef-e5ad-4bba-9aef-c6b88a2a3311"), new Guid("a6faf75a-f5d7-4c81-b27c-7a5d3541e376"), false, new Guid("784b06d2-3c95-43a9-a205-3fd32447c76b"), new Guid("e7dc9abe-cf4b-4f31-aa03-2f20914cbb04") },
                    { new Guid("227f53d2-e4a5-40e8-8f91-a23dbe663703"), new Guid("ad68a87e-2ce2-4552-8f83-ecacbde41e19"), false, new Guid("1558b67c-5a96-4c17-b02b-1b5e99e6ea10"), new Guid("94b85437-9a05-4e5f-b358-bc5399b13e5f") },
                    { new Guid("38de1433-1451-41db-9bae-110d60414578"), new Guid("a6faf75a-f5d7-4c81-b27c-7a5d3541e376"), false, new Guid("3a3ac8d7-648e-4b98-86f5-4b4744bb8594"), new Guid("e7dc9abe-cf4b-4f31-aa03-2f20914cbb04") },
                    { new Guid("590fb9e5-ffed-43f6-8eec-e5df00ae18a5"), new Guid("6b3e4e36-f99f-4f44-bf85-8066cb1e4298"), false, new Guid("f02d43ea-d91c-4e05-8b07-73e514bf4227"), new Guid("c8900e68-e676-4459-a7a7-412f62e21a90") },
                    { new Guid("9f4b32a2-9b3b-47ca-99e8-364599594a4a"), new Guid("6b3e4e36-f99f-4f44-bf85-8066cb1e4298"), false, new Guid("855460ea-b426-4889-91ea-815062120dca"), new Guid("c8900e68-e676-4459-a7a7-412f62e21a90") },
                    { new Guid("a4cbfcf5-1afb-41d9-937d-52c641491f0d"), new Guid("66e3e11b-857b-4df5-abab-1501a0277670"), false, new Guid("1c61c164-e173-4095-9f78-d34ec5d00773"), new Guid("3be9ff9f-b5d9-4d84-babc-f6d63b6325d2") }
                });

            migrationBuilder.InsertData(
                table: "tblShipCoordinate",
                columns: new[] { "Id", "ColCoord", "IsHit", "RowCoord", "ShipId" },
                values: new object[,]
                {
                    { new Guid("546337b0-fb27-4a31-a5be-f9e8cb3d4b7e"), 3, false, 3, new Guid("227f53d2-e4a5-40e8-8f91-a23dbe663703") },
                    { new Guid("76723d7d-4730-4b20-8ead-3658448b55da"), 2, false, 1, new Guid("9f4b32a2-9b3b-47ca-99e8-364599594a4a") },
                    { new Guid("89aac205-924b-4ec5-9cf0-fb27e486fd1b"), 5, false, 5, new Guid("183f7aef-e5ad-4bba-9aef-c6b88a2a3311") },
                    { new Guid("ba4d2c58-9177-41b8-8e4a-955494c3239c"), 4, false, 4, new Guid("a4cbfcf5-1afb-41d9-937d-52c641491f0d") },
                    { new Guid("c1c1555f-7ce7-4b48-b7de-a0cbe42a1611"), 1, false, 1, new Guid("38de1433-1451-41db-9bae-110d60414578") },
                    { new Guid("e0b03c7e-8ee3-498c-975e-3a64658b925b"), 2, false, 2, new Guid("590fb9e5-ffed-43f6-8eec-e5df00ae18a5") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("117f7bcb-835a-4480-9996-9f1b372cd69e"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("234721a6-59c8-4119-bb0f-5403f666db80"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("36833373-dc2c-4f8f-8c9d-59f4a754878e"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("88c1a46c-226f-4bca-ba83-851e1f38e6ff"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("b9461b53-c499-4069-a967-99db1fed7e85"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("c8eb80a0-e80d-45ed-a61e-23b6ee9dd6cb"));

            migrationBuilder.DeleteData(
                table: "tblMove",
                keyColumn: "Id",
                keyValue: new Guid("cb0606a6-8786-4d6d-b578-2e298c7fdc19"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("546337b0-fb27-4a31-a5be-f9e8cb3d4b7e"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("76723d7d-4730-4b20-8ead-3658448b55da"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("89aac205-924b-4ec5-9cf0-fb27e486fd1b"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("ba4d2c58-9177-41b8-8e4a-955494c3239c"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("c1c1555f-7ce7-4b48-b7de-a0cbe42a1611"));

            migrationBuilder.DeleteData(
                table: "tblShipCoordinate",
                keyColumn: "Id",
                keyValue: new Guid("e0b03c7e-8ee3-498c-975e-3a64658b925b"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("183f7aef-e5ad-4bba-9aef-c6b88a2a3311"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("227f53d2-e4a5-40e8-8f91-a23dbe663703"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("38de1433-1451-41db-9bae-110d60414578"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("590fb9e5-ffed-43f6-8eec-e5df00ae18a5"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("9f4b32a2-9b3b-47ca-99e8-364599594a4a"));

            migrationBuilder.DeleteData(
                table: "tblShip",
                keyColumn: "Id",
                keyValue: new Guid("a4cbfcf5-1afb-41d9-937d-52c641491f0d"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("66e3e11b-857b-4df5-abab-1501a0277670"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("6b3e4e36-f99f-4f44-bf85-8066cb1e4298"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("a6faf75a-f5d7-4c81-b27c-7a5d3541e376"));

            migrationBuilder.DeleteData(
                table: "tblGame",
                keyColumn: "Id",
                keyValue: new Guid("ad68a87e-2ce2-4552-8f83-ecacbde41e19"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("1558b67c-5a96-4c17-b02b-1b5e99e6ea10"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("1c61c164-e173-4095-9f78-d34ec5d00773"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("3a3ac8d7-648e-4b98-86f5-4b4744bb8594"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("784b06d2-3c95-43a9-a205-3fd32447c76b"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("855460ea-b426-4889-91ea-815062120dca"));

            migrationBuilder.DeleteData(
                table: "tblShipType",
                keyColumn: "Id",
                keyValue: new Guid("f02d43ea-d91c-4e05-8b07-73e514bf4227"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("3be9ff9f-b5d9-4d84-babc-f6d63b6325d2"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("94b85437-9a05-4e5f-b358-bc5399b13e5f"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("c8900e68-e676-4459-a7a7-412f62e21a90"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("e7dc9abe-cf4b-4f31-aa03-2f20914cbb04"));

            migrationBuilder.DropColumn(
                name: "GameName",
                table: "tblGame");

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
    }
}
