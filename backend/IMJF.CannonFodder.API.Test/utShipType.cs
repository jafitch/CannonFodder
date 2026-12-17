namespace IMJF.CannonFodder.API.Test
{
    [TestClass]
    public class utShipType : utBase<ShipType>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            await LoadTestAsync<ShipType>(4);
        }
        [TestMethod]
        public async Task InsertTestAsync()
        {

            await base.InsertTestAsync<ShipType>(new ShipType
            {

                Name = "Test ShipType",
                Size = 5
            });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            Guid id = await base.InsertTestAsync<ShipType>(new ShipType
            {
                Name = "ST" + Guid.NewGuid().ToString("N").Substring(0, 4),
                Size = 2
            }, false);

            await base.DeleteByIdTestAsync<ShipType>(id, false);
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            await base.LoadByIdTestAsync<ShipType>(e => e.Name == "Other");
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            await base.UpdateTestAsync<ShipType>(e => e.Name == "Other", new ShipType
            {
                Size = 10
            });

        }


    }
}