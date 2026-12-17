namespace IMJF.CannonFodder.BL.Test
{
    [TestClass]
    public class utMove : utBase<tblMove>
    {

        [TestMethod]
        public async Task LoadAsyncTest()
        {
            List<Move> moves = await new MoveManager(options, logger).LoadAsync();
            int expected = 7;
            Assert.AreEqual(expected, moves.Count);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            Move move = new Move
           {
                AttackUserId = (await new UserManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                GameId = (await new GameManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                RowCoord = 1,
                ColCoord = 1,
                Result = "Hit"


            };

            Guid result = await new MoveManager(options, logger).InsertAsync(move, true);
            Assert.AreNotEqual(result, Guid.Empty);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            var manager = new MoveManager(options, logger);
            Move move = (await manager.LoadAsync()).FirstOrDefault()!;
            Assert.IsNotNull(move, "No data available to test Update.");

            move.RowCoord = 2;


            int result = await manager.UpdateAsync(move,true);

            Assert.IsTrue(result > 0);
        
        }

        [TestMethod]
        public async Task DeleteTest()
        {
            var manager = new MoveManager(options, logger);
            var userManager = new UserManager(options, logger);

            
            Move moveToDelete = new Move
            {
                AttackUserId = (await new UserManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                GameId = (await new GameManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                RowCoord = 1,
                ColCoord = 1,
                Result = "Hit"
            };

            Guid insertedId = await manager.InsertAsync(moveToDelete, false);

            
            int result = await manager.DeleteAsync(insertedId, false);

            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Move move = (await new MoveManager(options, logger).LoadAsync()).FirstOrDefault()!;
            Assert.AreEqual(new MoveManager(options, logger).LoadByIdAsync(move.Id).Result.Id, move.Id);
        }


    }
}
