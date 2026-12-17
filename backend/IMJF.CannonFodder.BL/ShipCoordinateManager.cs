using IMJF.CannonFodder.BL;
using IMJF.CannonFodder.BL.Models;

namespace IMJF.CannonFodder.BL
{
    public class ShipCoordinateManager : GenericManager<tblShipCoordinate>
    {
        public ShipCoordinateManager(DbContextOptions<CannonFodderEntities> options, ILogger logger) : base(options, logger) { }

        public async Task<Guid> InsertAsync(ShipCoordinate shipcoordinate, bool rollback = false)
        {
            try
            {
                tblShipCoordinate row = Map<ShipCoordinate, tblShipCoordinate>(shipcoordinate);
                return await base.InsertAsync(row,
                                              e => e.Id == shipcoordinate.Id,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(ShipCoordinate shipcoordinate, bool rollback = false)
        {
            try
            {
                tblShipCoordinate row = Map<ShipCoordinate, tblShipCoordinate>(shipcoordinate);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<ShipCoordinate>> LoadAsync()
        {
            try
            {
                List<ShipCoordinate> rows = new List<ShipCoordinate>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblShipCoordinate, ShipCoordinate>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<string[,]> GenerateShipCoordinateReportAsync()
        {
            try
            {
                Expression<Func<tblShipCoordinate, object>>[]? includeProperties = null;

                Func<tblShipCoordinate, ShipCoordinateReport> mapFunction = coord =>
                {
                    return new ShipCoordinateReport
                    {
                        Id = coord.Id.ToString(),
                        ShipId = coord.ShipId.ToString(),
                        RowCoord = coord.RowCoord.ToString(),
                        ColCoord = coord.ColCoord.ToString(),
                        IsHit = coord.IsHit ? "Yes" : "No"
                    };
                };

                string[] columns = new[] { "Id", "ShipId", "RowCoord", "ColCoord", "IsHit" };
                return await GenerateReportAsync(mapFunction, columns, null, includeProperties);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
