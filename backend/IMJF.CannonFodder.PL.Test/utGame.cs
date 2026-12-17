using IMJF.CannonFodder.PL.Entities;

namespace IMJF.CannonFodder.PL.Test
{
    [TestClass]
    public  class utGame : utBase<tblGame>
    {
        [TestMethod]
        public void LoadTest()
        {
            Load(4);
        }

        [TestMethod]
        public void InsertTest()
        {
            // Make an entity
            tblGame entity = new tblGame();
            entity.User1Id = base.Load().FirstOrDefault()!.User1Id;
            entity.User2Id = base.Load().FirstOrDefault()!.User2Id;
            entity.User1Turn = true;
            entity.WinnerId = base.Load().FirstOrDefault()!.WinnerId;
            entity.GameState = "In Progress";
            entity.StartedAt = DateTime.UtcNow;
            entity.EndedAt = null;
                
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblGame - use the first one
            tblGame entity = base.Load().FirstOrDefault()!;

            // Change a property value
            entity.GameState = "Test";

            int result = UpdateTest(entity);

            Assert.IsGreaterThan(0, result);
        }

        [TestMethod]
        public void DeleteTest()
        {
            // Get an existing game to reuse valid IDs
            tblGame existingGame = base.Load().FirstOrDefault()!;

            // Create a new game entity to delete
            tblGame toDelete = new tblGame();
            toDelete.User1Id = existingGame.User1Id;
            toDelete.User2Id = existingGame.User2Id;
            toDelete.User1Turn = false;
            toDelete.WinnerId = existingGame.WinnerId;
            toDelete.GameState = "Test";
            toDelete.StartedAt = DateTime.UtcNow;
            toDelete.EndedAt = null;

            int insertResult = InsertTest(toDelete);

            // Select * from tblGame where id = 3
            var entity = base.Load().FirstOrDefault(e => e.Id == toDelete.Id)!;

            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            tblGame item = base.Load()!.FirstOrDefault()!;
            var entity = dc.tblGames.Where(e => e.Id == item.Id).FirstOrDefault()!;
            Assert.AreEqual(item.Id, entity.Id);
        }

    }
}
