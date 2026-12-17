using Castle.Core.Resource;

namespace IMJF.CannonFodder.BL.Test
{
    [TestClass]
    public class utShip : utBase<tblShip>
    {

        [TestMethod]
        public async Task LoadAsyncTest()
        {
            List<Ship> ships = await new ShipManager(options, logger).LoadAsync();
            int expected = 6;
            Assert.AreEqual(expected, ships.Count);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            Ship ship = new Ship
           {
                GameId= (await new GameManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                UserId = (await new UserManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                IsSunk = false,
                ShipTypeId = (await new ShipTypeManager(options, logger).LoadAsync()).FirstOrDefault()!.Id
            };

            Guid result = await new ShipManager(options, logger).InsertAsync(ship, true);
            Assert.AreNotEqual(result, Guid.Empty);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            var manager = new ShipManager(options, logger);
            Ship ship = (await manager.LoadAsync()).FirstOrDefault()!;
            Assert.IsNotNull(ship, "No data available to test Update.");
            ship.IsSunk = !ship.IsSunk;


            int result = await manager.UpdateAsync(ship,true);

            Assert.IsTrue(result > 0);
        
        }

        [TestMethod]
        public async Task DeleteTest()
        {
            var manager = new ShipManager(options, logger);
            var userManager = new UserManager(options, logger);

            
            Ship shipToDelete = new Ship
            {
                GameId = (await new GameManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                UserId = (await new UserManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                IsSunk = false,
                ShipTypeId = (await new ShipTypeManager(options, logger).LoadAsync()).FirstOrDefault()!.Id
            };

            Guid insertedId = await manager.InsertAsync(shipToDelete, false);

            
            int result = await manager.DeleteAsync(insertedId, false);

            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Ship ship = (await new ShipManager(options, logger).LoadAsync()).FirstOrDefault()!;
            Assert.AreEqual(new ShipManager(options, logger).LoadByIdAsync(ship.Id).Result.Id, ship.Id);
        }


    }
}
