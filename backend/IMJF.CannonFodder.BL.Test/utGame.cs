namespace IMJF.CannonFodder.BL.Test
{
    [TestClass]
    public class utGame : utBase<tblGame>
    {

        [TestMethod]
        public async Task LoadAsyncTest()
        {
            List<Game> games = await new GameManager(options, logger).LoadAsync();
            int expected = 4;
            Assert.AreEqual(expected, games.Count);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            Game game = new Game
           {
                User1Id = (await new UserManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                User2Id = (await new UserManager(options, logger).LoadAsync()).Skip(1).FirstOrDefault()!.Id,
                User1Turn = true,
                GameState = "In Progress",
                StartedAt = DateTime.UtcNow,
                EndedAt = null,
                WinnerId= null
            };

            Guid result = await new GameManager(options, logger).InsertAsync(game, true);
            Assert.AreNotEqual(result, Guid.Empty);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            var manager = new GameManager(options, logger);
            Game game = (await manager.LoadAsync()).FirstOrDefault()!;
            Assert.IsNotNull(game, "No data available to test Update.");

            game.User1Turn = !game.User1Turn;

           
            int result = await manager.UpdateAsync(game,true);

            Assert.IsTrue(result > 0);
        
        }

        [TestMethod]
        public async Task DeleteTest()
        {
            var manager = new GameManager(options, logger);
            var userManager = new UserManager(options, logger);

            
            Game gameToDelete = new Game
            {
                User1Id = (await userManager.LoadAsync()).FirstOrDefault()!.Id,
                User2Id = (await userManager.LoadAsync()).Skip(1).FirstOrDefault()!.Id,
                User1Turn = true,
                GameState = "To Be Deleted",
                StartedAt = DateTime.UtcNow
            };

            Guid insertedId = await manager.InsertAsync(gameToDelete, false);

            
            int result = await manager.DeleteAsync(insertedId, false);

            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Game game = (await new GameManager(options, logger).LoadAsync()).FirstOrDefault()!;
            Assert.AreEqual(new GameManager(options, logger).LoadByIdAsync(game.Id).Result.Id, game.Id);
        }


    }
}
