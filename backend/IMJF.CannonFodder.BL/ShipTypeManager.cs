namespace IMJF.CannonFodder.BL
{
    public class ShipTypeManager : GenericManager<tblShipType>
    {
        public ShipTypeManager(DbContextOptions<CannonFodderEntities> options, ILogger logger) : base(options, logger) { }

        public async Task<Guid> InsertAsync(ShipType shiptype, bool rollback = false)
        {
            try
            {
                tblShipType row = Map<ShipType, tblShipType>(shiptype);
                return await base.InsertAsync(row,
                                              e => e.Name == shiptype.Name,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(ShipType shiptype, bool rollback = false)
        {
            try
            {
                tblShipType row = Map<ShipType, tblShipType>(shiptype);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<ShipType>> LoadAsync()
        {
            try
            {
                List<ShipType> rows = new List<ShipType>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblShipType, ShipType>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<string[,]> GenerateShipTypeReportAsync()
        {
            try
            {
                Expression<Func<tblShipType, object>>[]? includeProperties = null;

                Func<tblShipType, ShipTypeReport> mapFunction = shipType =>
                {
                    return new ShipTypeReport
                    {
                        Id = shipType.Id.ToString(),
                        Name = shipType.Name,
                        Size = shipType.Size.ToString()
                    };
                };

                string[] columns = new[] { "Id", "Name", "Size" };
                return await GenerateReportAsync(mapFunction, columns, null, includeProperties);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
