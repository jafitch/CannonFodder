namespace IMJF.CannonFodder.BL.Models.Test
{
    [TestClass]
    public sealed class utShipType
    {
        [TestMethod]
        public void CheckTest()
        {
            ShipType entity = new ShipType();
            Assert.IsNotNull(entity);
        }
    }
}
