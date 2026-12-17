namespace IMJF.CannonFodder.BL.Test
{
    [TestClass]
    public class utShipCoordinate : utBase<tblShipCoordinate>
    {

        [TestMethod]
        public async Task LoadAsyncTest()
        {
            List<ShipCoordinate> shipcoordinates = await new ShipCoordinateManager(options, logger).LoadAsync();
            int expected = 6;
            Assert.AreEqual(expected, shipcoordinates.Count);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            ShipCoordinate shipcoordinate = new ShipCoordinate
           {
                ShipId=(await new ShipManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                RowCoord = 1,
                ColCoord = 1,
                IsHit = false
            };

            Guid result = await new ShipCoordinateManager(options, logger).InsertAsync(shipcoordinate, true);
            Assert.AreNotEqual(result, Guid.Empty);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            var manager = new ShipCoordinateManager(options, logger);
            ShipCoordinate shipcoordinate = (await manager.LoadAsync()).FirstOrDefault()!;
            Assert.IsNotNull(shipcoordinate, "No data available to test Update.");

            shipcoordinate.IsHit = !shipcoordinate.IsHit;


            int result = await manager.UpdateAsync(shipcoordinate,true);

            Assert.IsTrue(result > 0);
        
        }

        [TestMethod]
        public async Task DeleteTest()
        {
            var manager = new ShipCoordinateManager(options, logger);
            var userManager = new UserManager(options, logger);

            
            ShipCoordinate shipcoordinateToDelete = new ShipCoordinate
            {
                ShipId = (await new ShipManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                RowCoord = 1,
                ColCoord = 1,
                IsHit = false
            };

            Guid insertedId = await manager.InsertAsync(shipcoordinateToDelete, false);

            
            int result = await manager.DeleteAsync(insertedId, false);

            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            ShipCoordinate shipcoordinate = (await new ShipCoordinateManager(options, logger).LoadAsync()).FirstOrDefault()!;
            Assert.AreEqual(new ShipCoordinateManager(options, logger).LoadByIdAsync(shipcoordinate.Id).Result.Id, shipcoordinate.Id);
        }


    }
}
