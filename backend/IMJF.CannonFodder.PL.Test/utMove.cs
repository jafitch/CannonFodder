using IMJF.CannonFodder.PL.Entities;

namespace IMJF.CannonFodder.PL.Test
{
    [TestClass]
    public  class utMove : utBase<tblMove>
    {
        [TestMethod]
        public void LoadTest()
        {
            Load(7);
        }

        [TestMethod]
        public void InsertTest()
        {
            // Make an entity
            tblMove entity = new tblMove();
            entity.GameId = base.Load().FirstOrDefault()!.GameId;
            entity.AttackUserId = base.Load().FirstOrDefault()!.AttackUserId;
            entity.RowCoord = 0;
            entity.ColCoord = 0;
            entity.Result = "Hit";
                
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblMove - use the first one
            tblMove entity = base.Load().FirstOrDefault()!;

            // Change a property value
            entity.Result = "Miss";

            int result = UpdateTest(entity);

            Assert.IsGreaterThan(0, result);
        }

        [TestMethod]
        public void DeleteTest()
        {
            // Get an existing move to reuse valid IDs
            tblMove existingMove = base.Load().FirstOrDefault()!;

            // Create a new move entity to delete
            tblMove toDelete = new tblMove();
            toDelete.GameId = existingMove.GameId;
            toDelete.AttackUserId = existingMove.AttackUserId;
            toDelete.RowCoord = 0;
            toDelete.ColCoord = 0;
            toDelete.Result = "Miss";

            int insertResult = InsertTest(toDelete);

            // Select * from tblMove where id = 3
            var entity = base.Load().FirstOrDefault(e => e.Id == toDelete.Id)!;

            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            tblMove item = base.Load()!.FirstOrDefault()!;
            var entity = dc.tblMoves.Where(e => e.Id == item.Id).FirstOrDefault()!;
            Assert.AreEqual(item.Id, entity.Id);
        }

    }
}
