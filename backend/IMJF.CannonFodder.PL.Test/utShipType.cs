using IMJF.CannonFodder.PL.Entities;

namespace IMJF.CannonFodder.PL.Test
{
    [TestClass]
    public  class utShipType : utBase<tblShipType>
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
            tblShipType entity = new tblShipType();
            entity.Name = "Flying Dutchman";
            entity.Size = 6;
                
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblShipType - use the first one
            tblShipType entity = base.Load().FirstOrDefault()!;

            // Change a property value
            entity.Size = 7;

            int result = UpdateTest(entity);

            Assert.IsGreaterThan(0, result);
        }

        [TestMethod]
        public void DeleteTest()
        {
            // Get an existing shiptype to reuse valid user IDs
            tblShipType existingShipType = base.Load().FirstOrDefault()!;

            // Create a new shiptype entity to delete
            tblShipType toDelete = new tblShipType();
            toDelete.Name = existingShipType.Name;
            toDelete.Size = existingShipType.Size;

            int insertResult = InsertTest(toDelete);

            // Select * from tblShipType where id = 3
            var entity = base.Load().FirstOrDefault(e => e.Id == toDelete.Id)!;

            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            tblShipType item = base.Load()!.FirstOrDefault()!;
            var entity = dc.tblShipTypes.Where(e => e.Id == item.Id).FirstOrDefault()!;
            Assert.AreEqual(item.Id, entity.Id);
        }

    }
}
