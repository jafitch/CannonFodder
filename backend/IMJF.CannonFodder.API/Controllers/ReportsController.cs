using Microsoft.AspNetCore.Mvc;
using IMJF.CannonFodder.BL;
using ClosedXML.Excel;

namespace IMJF.CannonFodder.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly DbContextOptions<CannonFodderEntities> options;
        private readonly ILogger<ReportsController> logger;
        private readonly string exportPath = "C:\\Reports"; // Configure this path as needed

        public ReportsController(DbContextOptions<CannonFodderEntities> options, ILogger<ReportsController> logger)
        {
            this.options = options;
            this.logger = logger;
            Directory.CreateDirectory(exportPath);
        }

        /// <summary>
        /// Generates a comprehensive report from all managers (Excel and PDF)
        /// </summary>
        /// <returns>Report data for all sheets</returns>
        [HttpGet("full")]
        public async Task<IActionResult> GenerateFullReport()
        {
            try
            {
                var reportService = new ReportService(options, logger);
                var reportData = await reportService.GenerateFullReportAsync();

                return Ok(new
                {
                    success = true,
                    message = "Full report generated successfully",
                    generatedAt = reportData.GeneratedAt,
                    totalSheets = reportData.Reports.Count,
                    sheets = reportData.Reports.Keys.ToList()
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to generate full report");
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Generates a game-only report (optional gameState filter)
        /// </summary>
        [HttpGet("game")]
        public async Task<IActionResult> GenerateGameReport([FromQuery] string? gameState = null)
        {
            try
            {
                var gameManager = new GameManager(options, logger);
                string[,] reportData = await gameManager.GenerateGameReportAsync(gameState);

                return Ok(new
                {
                    success = true,
                    message = "Report generated successfully",
                    data = reportData,
                    recordCount = reportData.GetLength(0) - 1
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to generate game report");
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Generates a users-only report
        /// </summary>
        [HttpGet("users")]
        public async Task<IActionResult> GenerateUserReport()
        {
            try
            {
                var userManager = new UserManager(options, logger);
                string[,] reportData = await userManager.GenerateUserReportAsync();

                return Ok(new
                {
                    success = true,
                    message = "Report generated successfully",
                    data = reportData,
                    recordCount = reportData.GetLength(0) - 1
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to generate user report");
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Generates a ships-only report
        /// </summary>
        [HttpGet("ships")]
        public async Task<IActionResult> GenerateShipReport()
        {
            try
            {
                var shipManager = new ShipManager(options, logger);
                string[,] reportData = await shipManager.GenerateShipReportAsync();

                return Ok(new
                {
                    success = true,
                    message = "Report generated successfully",
                    data = reportData,
                    recordCount = reportData.GetLength(0) - 1
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to generate ship report");
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Generates a moves-only report
        /// </summary>
        [HttpGet("moves")]
        public async Task<IActionResult> GenerateMoveReport()
        {
            try
            {
                var moveManager = new MoveManager(options, logger);
                string[,] reportData = await moveManager.GenerateMoveReportAsync();

                return Ok(new
                {
                    success = true,
                    message = "Report generated successfully",
                    data = reportData,
                    recordCount = reportData.GetLength(0) - 1
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to generate move report");
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Generates a ship types-only report
        /// </summary>
        [HttpGet("shiptypes")]
        public async Task<IActionResult> GenerateShipTypeReport()
        {
            try
            {
                var shipTypeManager = new ShipTypeManager(options, logger);
                string[,] reportData = await shipTypeManager.GenerateShipTypeReportAsync();

                return Ok(new
                {
                    success = true,
                    message = "Report generated successfully",
                    data = reportData,
                    recordCount = reportData.GetLength(0) - 1
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to generate ship type report");
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Generates a ship coordinates-only report
        /// </summary>
        [HttpGet("coordinates")]
        public async Task<IActionResult> GenerateShipCoordinateReport()
        {
            try
            {
                var coordManager = new ShipCoordinateManager(options, logger);
                string[,] reportData = await coordManager.GenerateShipCoordinateReportAsync();

                return Ok(new
                {
                    success = true,
                    message = "Report generated successfully",
                    data = reportData,
                    recordCount = reportData.GetLength(0) - 1
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to generate coordinate report");
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Downloads the full comprehensive report as a multi-sheet Excel file
        /// </summary>
        /// <returns>Excel file (.xlsx) with all reports as separate sheets</returns>
        [HttpGet("full/download")]
        public async Task<IActionResult> GenerateFullReportDownload()
        {
            try
            {
                var gameManager = new GameManager(options, logger);
                string[,] gameReportData = await gameManager.GenerateGameReportAsync();

                // Create Excel workbook with single Games sheet
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Games");

                    int rows = gameReportData.GetLength(0);
                    int cols = gameReportData.GetLength(1);

                    // Write header row (first row)
                    for (int c = 0; c < cols; c++)
                    {
                        var cell = worksheet.Cell(1, c + 1);
                        cell.Value = gameReportData[0, c];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    }

                    // Write data rows
                    for (int r = 1; r < rows; r++)
                    {
                        for (int c = 0; c < cols; c++)
                        {
                            worksheet.Cell(r + 1, c + 1).Value = gameReportData[r, c];
                        }
                    }

                    // Auto-fit columns
                    worksheet.Columns().AdjustToContents();

                    // Save to memory stream
                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        // Create filename with timestamp
                        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                        string filename = $"CannonFodder_Games_Report_{timestamp}.xlsx";

                        // Return file for download
                        return File(stream.ToArray(),
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            filename);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to generate games report download");
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }
    }
}
