namespace IMJF.CannonFodder.BL.Test
{
    [TestClass]
    public class utUser : utBase<tblUser>
    {
        [TestMethod]
        public async Task LoginSuccessTest()
        {
            Assert.IsTrue(await new UserManager(options, logger).Login(new User { Username = "bfoote", Password = "maple" }));
            Assert.IsTrue(await new UserManager(options, logger).Login(new User { Username = "jfitch", Password = "pudding" }));
        }

        [TestMethod]
        public async Task LoginFailTestNoUserId()
        {
            try
            {
                Assert.IsTrue(await new UserManager(options, logger).Login(new User { Username= "", Password = "maple" }));
            }
            catch (LoginFailureException)
            {
                Assert.IsGreaterThan(0, 1);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        public async Task LoginFailTestBadPassword()
        {
            try
            {
                Assert.IsTrue(await new UserManager(options, logger).Login(new User { Username = "bfoote", Password = "birch" }));
            }
            catch (LoginFailureException)
            {
                Assert.IsGreaterThan(0, 1);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        public async Task LoginFailTestBadUserId()
        {
            try
            {
                Assert.IsTrue(await new UserManager(options, logger).Login(new User { Username = "foote", Password = "maple" }));
            }
            catch (LoginFailureException)
            {
                Assert.IsGreaterThan(0, 1);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        public async Task LoginFailTestNoPassword()
        {
            try
            {
                Assert.IsTrue(await new UserManager(options, logger).Login(new User { Username = "bfoote", Password = "" }));
            }
            catch (LoginFailureException)
            {
                Assert.IsGreaterThan(0, 1);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        public async Task LoadTest()
        {
            Assert.AreEqual(4, (await new UserManager(options, logger).LoadAsync()).Count);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            User user = new User()
            {
                Username= "testuser",
                Password = "testpassword"
            };

            Guid results = await new UserManager(options, logger).InsertAsync(user, true);
            Assert.AreNotEqual(Guid.Empty, results);
        }

    }
}
