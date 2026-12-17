using IMJF.CannonFodder.PL.Entities;

namespace IMJF.CannonFodder.PL.Test
{
    [TestClass]
    public  class utUser : utBase<tblUser>
    {
        [TestMethod]
        public void LoadTest()
        {
            Load(4);
        }

        [TestMethod]
        public void InsertTest()
        {
            // Make an entity
            tblUser entity = new tblUser();
            entity.Username = "User";
            entity.Password = "password";

                
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblUser - use the first one
            tblUser entity = base.Load().FirstOrDefault()!;

            // Change a property value
            entity.Username = "UserUpdate";

            int result = UpdateTest(entity);

            Assert.IsGreaterThan(0, result);
        }

        [TestMethod]
        public void DeleteTest()
        {
            // Create a new user entity to delete
            tblUser toDelete = new tblUser();
            toDelete.Username = "DeleteMe";
            toDelete.Password = "delete";


            int insertResult = InsertTest(toDelete);

            // Select * from tblUser where id = 3
            var entity = base.Load().FirstOrDefault(e => e.Id == toDelete.Id)!;

            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            tblUser item = base.Load()!.FirstOrDefault()!;
            var entity = dc.tblUsers.Where(e => e.Id == item.Id).FirstOrDefault()!;
            Assert.AreEqual(item.Id, entity.Id);
        }

    }
}
