namespace IMJF.CannonFodder.API.Test
{
    [TestClass]
    public class utShipCoordinate : utBase<ShipCoordinate>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            await LoadTestAsync<ShipCoordinate>(4);
        }
        [TestMethod]
        public async Task InsertTestAsync()
        {
            Guid shipTypeId = await base.GetId<ShipType>(e => e.Name == "Other");
            Guid shipId = await base.GetId<Ship>(e => e.ShipTypeId == shipTypeId);
            await base.InsertTestAsync<ShipCoordinate>(new ShipCoordinate
            {
                ShipId = shipId,
                RowCoord=10,
                ColCoord = 10,
                IsHit = false
            });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            Guid shipTypeId = await base.GetId<ShipType>(e => e.Name == "Other");
            Guid shipId = await base.GetId<Ship>(e => e.ShipTypeId == shipTypeId);
            await base.DeleteTestAsync<ShipCoordinate>(e => e.ShipId == shipId);
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            Guid shipTypeId = await base.GetId<ShipType>(e => e.Name == "Other");
            Guid shipId = await base.GetId<Ship>(e => e.ShipTypeId == shipTypeId);
            await base.LoadByIdTestAsync<ShipCoordinate>(e => e.ShipId == shipId);
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            Guid shipTypeId = await base.GetId<ShipType>(e => e.Name == "Other");
            Guid shipId = await base.GetId<Ship>(e => e.ShipTypeId == shipTypeId);
            await base.UpdateTestAsync<ShipCoordinate>(e => e.ShipId == shipId, new ShipCoordinate
            {
                ShipId = shipId,
                RowCoord = 10,
                ColCoord = 10,
                IsHit = true

            });


        }


    }
}