namespace IMJF.CannonFodder.API.Test
{
    [TestClass]
    public class utMove : utBase<Move>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            await LoadTestAsync<Move>(4);
        }
        [TestMethod]
        public async Task InsertTestAsync()
        {

            await base.InsertTestAsync<Move>(new Move
            {

                AttackUserId=await base.GetId<User>(e => e.Username == "bfoote"),
                GameId = await base.GetId<Game>(e => e.GameState == "Done"),
                RowCoord = 10,
                ColCoord = 10,
                Result = "Hit"

            });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            Guid attackUser = await base.GetId<User>(e => e.Username == "Other");
            await base.DeleteTestAsync<Move>(e => e.AttackUserId == attackUser);
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            Guid attackUser = await base.GetId<User>(e => e.Username == "Other");
            await base.LoadByIdTestAsync<Move>(e => e.AttackUserId == attackUser);
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            Guid attackUser = await base.GetId<User>(e => e.Username == "Other");
            await base.UpdateTestAsync<Move>(e => e.AttackUserId == attackUser, new Move
            {
                Result = "Hit"
            });

        }


    }
}