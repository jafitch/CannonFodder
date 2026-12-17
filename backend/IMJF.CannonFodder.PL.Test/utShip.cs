using IMJF.CannonFodder.PL.Entities;

namespace IMJF.CannonFodder.PL.Test
{
    [TestClass]
    public  class utShip : utBase<tblShip>
    {
        [TestMethod]
        public void LoadTest()
        {
            Load(6);
        }

        [TestMethod]
        public void InsertTest()
        {
            // Make an entity
            tblShip entity = new tblShip();
            entity.ShipTypeId = base.Load().FirstOrDefault()!.ShipTypeId;
            entity.IsSunk = false;
            entity.UserId = base.Load().FirstOrDefault()!.UserId;
            entity.GameId = base.Load().FirstOrDefault()!.GameId;
                
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblShip - use the first one
            tblShip entity = base.Load().FirstOrDefault()!;

            // Change a property value
            entity.IsSunk = true;

            int result = UpdateTest(entity);

            Assert.IsGreaterThan(0, result);
        }

        [TestMethod]
        public void DeleteTest()
        {
            // Get an existing ship to reuse valid IDs
            tblShip existingShip = base.Load().FirstOrDefault()!;

            // Create a new ship entity to delete
            tblShip toDelete = new tblShip();
            toDelete.ShipTypeId = existingShip.ShipTypeId;
            toDelete.IsSunk = false;
            toDelete.UserId = existingShip.UserId;
            toDelete.GameId = existingShip.GameId;

            int insertResult = InsertTest(toDelete);

            // Select * from tblShip where id = 3
            var entity = base.Load().FirstOrDefault(e => e.Id == toDelete.Id)!;

            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            tblShip item = base.Load()!.FirstOrDefault()!;
            var entity = dc.tblShips.Where(e => e.Id == item.Id).FirstOrDefault()!;
            Assert.AreEqual(item.Id, entity.Id);
        }

    }
}
