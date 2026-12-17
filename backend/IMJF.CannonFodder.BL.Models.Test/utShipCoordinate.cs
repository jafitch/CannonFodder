namespace IMJF.CannonFodder.BL.Models.Test
{
    [TestClass]
    public sealed class utShipCoordinate
    {
        [TestMethod]
        public void CheckTest()
        {
            ShipCoordinate entity = new ShipCoordinate();
            Assert.IsNotNull(entity);
        }
    }
}
