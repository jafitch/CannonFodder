namespace IMJF.CannonFodder.API.Test
{
    [TestClass]
    public class utGame : utBase<Game>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            await LoadTestAsync<Game>(4);
        }
        [TestMethod]
        public async Task InsertTestAsync()
        {
            
            await base.InsertTestAsync<Game>(new Game
            {
                
                User1Id=await base.GetId<User>(e => e.Username == "Other"),
                User2Id=await base.GetId<User>(e => e.Username == "bfoote"),
                User1Turn = true,
                GameState = "Test Game State",
                StartedAt = DateTime.Now
            });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            Guid id = await base.InsertTestAsync<Game>(new Game
            {
                User1Id = await base.GetId<User>(e => e.Username == "Other"),
                User2Id = await base.GetId<User>(e => e.Username == "bfoote"),
                User1Turn = true,
                GameState = "DG" + Guid.NewGuid().ToString("N").Substring(0, 4),
                StartedAt = DateTime.Now
            }, false);

            await base.DeleteByIdTestAsync<Game>(id, false);
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            await base.LoadByIdTestAsync<Game>(e => e.GameState == "Done");
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            await base.UpdateTestAsync<Game>(e => e.GameState == "Done", new Game
            {
                EndedAt = DateTime.Now,
                GameState = "Updated Game State"
            });

        }


    }
}