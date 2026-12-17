using IMJF.CannonFodder.PL.Entities;

namespace IMJF.CannonFodder.PL.Test
{
    [TestClass]
    public  class utShipCoordinate : utBase<tblShipCoordinate>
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
            tblShipCoordinate entity = new tblShipCoordinate();
            entity.ShipId = base.Load().FirstOrDefault()!.ShipId;
            entity.RowCoord = 0;
            entity.ColCoord = 0;
            entity.IsHit = true;
                
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblShipCoordinate - use the first one
            tblShipCoordinate entity = base.Load().FirstOrDefault()!;

            // Change a property value
            entity.IsHit = false;

            int result = UpdateTest(entity);

            Assert.IsGreaterThan(0, result);
        }

        [TestMethod]
        public void DeleteTest()
        {
            // Get an existing shipcoordinate to reuse valid IDs
            tblShipCoordinate existingShipCoordinate = base.Load().FirstOrDefault()!;

            // Create a new shipcoordinate entity to delete
            tblShipCoordinate toDelete = new tblShipCoordinate();
            toDelete.ShipId = existingShipCoordinate.ShipId;
            toDelete.RowCoord = 1;
            toDelete.ColCoord = 1;
            toDelete.IsHit = false;

            int insertResult = InsertTest(toDelete);

            // Select * from tblShipCoordinate where id = 3
            var entity = base.Load().FirstOrDefault(e => e.Id == toDelete.Id)!;

            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            tblShipCoordinate item = base.Load()!.FirstOrDefault()!;
            var entity = dc.tblShipCoordinates.Where(e => e.Id == item.Id).FirstOrDefault()!;
            Assert.AreEqual(item.Id, entity.Id);
        }

    }
}
