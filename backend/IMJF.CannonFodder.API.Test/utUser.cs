namespace IMJF.CannonFodder.API.Test
{
    [TestClass]
    public class utUser : utBase<User>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            await LoadTestAsync<User>(4);
        }
        [TestMethod]
        public async Task InsertTestAsync()
        {
            await base.InsertTestAsync<User>(new User
            {
                Username = "testuser",
                Password = "TestPassword123"
            });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            Guid id = await base.InsertTestAsync<User>(new User
            {
                Username = "du" + Guid.NewGuid().ToString("N").Substring(0, 6),
                Password = "DeletePass123"
            }, false);

            await base.DeleteByIdTestAsync<User>(id, false);
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            await base.LoadByIdTestAsync<User>(e => e.Username == "Other");
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            await base.UpdateTestAsync<User>(e => e.Username == "Other", new User { Username = "Test" });

        }


    }
}