namespace IMJF.CannonFodder.BL.Test
{
    [TestClass]
    public abstract class utBase<T> where T : class
    {
        public required CannonFodderEntities dc;
        protected IDbContextTransaction? transaction;

        private IConfigurationRoot configuration;
        protected DbContextOptions<CannonFodderEntities> options;
        protected readonly ILogger logger;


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
