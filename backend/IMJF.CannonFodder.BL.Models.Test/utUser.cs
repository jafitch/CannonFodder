namespace IMJF.CannonFodder.BL.Models.Test
{
    [TestClass]
    public sealed class utUser
    {
        [TestMethod]
        public void CheckTest()
        {
            User entity = new User();
            Assert.IsNotNull(entity);
        }
    }
}
