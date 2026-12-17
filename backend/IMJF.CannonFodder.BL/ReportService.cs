namespace IMJF.CannonFodder.BL
{
    /// <summary>
    /// Service for aggregating reports from all managers
    /// </summary>
    public class ReportService
    {
        private readonly DbContextOptions<CannonFodderEntities> options;
        private readonly ILogger logger;

        public ReportService(DbContextOptions<CannonFodderEntities> options, ILogger logger)
        {
            this.options = options;
            this.logger = logger;
        }

        /// <summary>
        /// Generates a comprehensive report with data from all managers
        /// </summary>
        public async Task<ComprehensiveReportData> GenerateFullReportAsync()
        {
            try
            {
                var report = new ComprehensiveReportData
                {
                    GeneratedAt = DateTime.Now,
                    Reports = new Dictionary<string, string[,]>()
                };

                logger?.LogWarning("Starting comprehensive report generation");

                // Generate reports from each manager
                try
                {
                    var gameManager = new GameManager(options, logger);
                    report.Reports["Games"] = await gameManager.GenerateGameReportAsync();
                    logger?.LogWarning("Games report generated successfully");
                }
                catch (Exception ex)
                {
                    logger?.LogError(ex, "Failed to generate games report");
                }

                try
                {
                    var userManager = new UserManager(options, logger);
                    report.Reports["Users"] = await userManager.GenerateUserReportAsync();
                    logger?.LogWarning("Users report generated successfully");
                }
                catch (Exception ex)
                {
                    logger?.LogError(ex, "Failed to generate users report");
                }

                try
                {
                    var shipManager = new ShipManager(options, logger);
                    report.Reports["Ships"] = await shipManager.GenerateShipReportAsync();
                    logger?.LogWarning("Ships report generated successfully");
                }
                catch (Exception ex)
                {
                    logger?.LogError(ex, "Failed to generate ships report");
                }

                try
                {
                    var moveManager = new MoveManager(options, logger);
                    report.Reports["Moves"] = await moveManager.GenerateMoveReportAsync();
                    logger?.LogWarning("Moves report generated successfully");
                }
                catch (Exception ex)
                {
                    logger?.LogError(ex, "Failed to generate moves report");
                }

                try
                {
                    var shipTypeManager = new ShipTypeManager(options, logger);
                    report.Reports["ShipTypes"] = await shipTypeManager.GenerateShipTypeReportAsync();
                    logger?.LogWarning("ShipTypes report generated successfully");
                }
                catch (Exception ex)
                {
                    logger?.LogError(ex, "Failed to generate ship types report");
                }

                try
                {
                    var coordManager = new ShipCoordinateManager(options, logger);
                    report.Reports["ShipCoordinates"] = await coordManager.GenerateShipCoordinateReportAsync();
                    logger?.LogWarning("ShipCoordinates report generated successfully");
                }
                catch (Exception ex)
                {
                    logger?.LogError(ex, "Failed to generate ship coordinates report");
                }

                logger?.LogWarning("Full report generated with {SheetCount} sheets", report.Reports.Count);

                return report;
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Failed to generate full report");
                throw;
            }
        }
    }

    /// <summary>
    /// Container for comprehensive report data with all manager reports
    /// </summary>
    public class ComprehensiveReportData
    {
        public DateTime GeneratedAt { get; set; }
        public Dictionary<string, string[,]> Reports { get; set; } = new();
    }
}
