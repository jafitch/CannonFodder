namespace IMJF.CannonFodder.BL.Models.Test
{
    [TestClass]
    public sealed class utGame
    {
        [TestMethod]
        public void CheckTest()
        {
            Game entity = new Game();
            Assert.IsNotNull(entity);
        }
    }
}
