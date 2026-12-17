namespace IMJF.CannonFodder.BL.Test
{
    [TestClass]
    public class utShipType : utBase<tblShipType>
    {

        [TestMethod]
        public async Task LoadAsyncTest()
        {
            List<ShipType> shiptypes = await new ShipTypeManager(options, logger).LoadAsync();
            int expected = 6;
            Assert.AreEqual(expected, shiptypes.Count);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            var manager = new ShipTypeManager(options, logger);
            ShipType shiptype = (await manager.LoadAsync()).FirstOrDefault()!;
            Assert.IsNotNull(shiptype, "No data available to test Update.");

            shiptype.Name = "Updated Ship Type Name";


            int result = await manager.UpdateAsync(shiptype,true);

            Assert.IsTrue(result > 0);
        
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            ShipType shiptype = (await new ShipTypeManager(options, logger).LoadAsync()).FirstOrDefault()!;
            Assert.AreEqual(new ShipTypeManager(options, logger).LoadByIdAsync(shiptype.Id).Result.Id, shiptype.Id);
        }


    }
}
