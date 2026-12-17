namespace IMJF.CannonFodder.API.Test
{
    [TestClass]
    public class utShip : utBase<Ship>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            await LoadTestAsync<Ship>(4);
        }
        [TestMethod]
        public async Task InsertTestAsync()
        {

            await base.InsertTestAsync<Ship>(new Ship
            {

                GameId = await base.GetId<Game>(e => e.GameState == "Done"),
                ShipTypeId = await base.GetId<ShipType>(e => e.Name == "Other"),
                UserId = await base.GetId<User>(e => e.Username == "Other"),
                IsSunk = false
            });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            Guid id = await base.InsertTestAsync<Ship>(new Ship
            {
                GameId = await base.GetId<Game>(e => e.GameState == "Done"),
                ShipTypeId = await base.GetId<ShipType>(e => e.Name == "Other"),
                UserId = await base.GetId<User>(e => e.Username == "bfoote"),
                IsSunk = false
            }, false);

            await base.DeleteByIdTestAsync<Ship>(id, false);
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            Guid shipType = await base.GetId<ShipType>(e => e.Name == "Other");
            Guid userId = await base.GetId<User>(e => e.Username == "Other");
            await base.LoadByIdTestAsync<Ship>(e => e.ShipTypeId == shipType && e.UserId == userId);
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            Guid shipType = await base.GetId<ShipType>(e => e.Name == "Other");
            Guid userId = await base.GetId<User>(e => e.Username == "Other");
            await base.UpdateTestAsync<Ship>(e => e.ShipTypeId == shipType && e.UserId == userId, new Ship
            {
                IsSunk = true
            });
            

        }


    }
}