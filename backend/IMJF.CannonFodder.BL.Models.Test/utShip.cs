namespace IMJF.CannonFodder.BL.Models.Test
{
    [TestClass]
    public sealed class utShip
    {
        [TestMethod]
        public void CheckTest()
        {
            Ship entity = new Ship();
            Assert.IsNotNull(entity);
        }
    }
}
