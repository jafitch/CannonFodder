namespace IMJF.CannonFodder.BL.Models.Test
{
    [TestClass]
    public sealed class utMove
    {
        [TestMethod]
        public void CheckTest()
        {
            Move entity = new Move();
            Assert.IsNotNull(entity);
        }
    }
}
