using IMJF.CannonFodder.PL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;

namespace IMJF.CannonFodder.PL.Test
{
    [TestClass]
    public abstract class utBase<T> where T : class
    {
        public required CannonFodderEntities dc;
        protected IDbContextTransaction? transaction;

        private IConfigurationRoot? configuration;
        private DbContextOptions<CannonFodderEntities>? options;

        public utBase()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            configuration = builder.Build();

            options = new DbContextOptionsBuilder<CannonFodderEntities>()
                .UseSqlServer(configuration.GetConnectionString("GroupProjectConnection"))
                .UseLazyLoadingProxies()
                .Options;

            dc = new CannonFodderEntities(options);
        }

        public List<T> Load()
        {
            return dc.Set<T>().ToList();
        }

        //public T LoadByIdTest(Guid id)
        //{
        //    return dc.Set<T>().Where(x => x.Id == id).ToList();
        //}

        public void Load(int expected)
        {
            Assert.HasCount(expected, dc.Set<T>().ToList());

        }

        public int InsertTest(T entity)
        {
            dc.Set<T>().Add(entity);
            return dc.SaveChanges();
        }


        public int DeleteTest(T entity)
        {
            dc.Set<T>().Remove(entity);
            return dc.SaveChanges();
        }

        public int UpdateTest(T entity)
        {
            dc.Entry(entity).State = EntityState.Modified;
            return dc.SaveChanges();
        }

        [TestInitialize]
        public void Initialize()
        {
            transaction = dc.Database.BeginTransaction();
        }

        [TestCleanup]
        public void Cleanup()
        {
            transaction?.Rollback();
            transaction?.Dispose();
            dc = null!;
        }
    }
}
