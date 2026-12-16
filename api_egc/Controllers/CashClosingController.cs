using api_egc.Middles;
using api_egc.Models.CashClosing;
using api_egc.Models.CashClosing.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace api_egc.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CashClosingController(ILogger<CashClosingController> logger, IConfiguration configuration) : Controller
    {
        private readonly ILogger<CashClosingController> _logger = logger;
        private readonly IConfiguration _configuration = configuration;

        [HttpGet]
        [Route("get_ping")]
        public IActionResult GetPing()
        {
            return Ok(new
            {
                ok = true,
                message = "GetPing ... CashClosingController"
            });
        }

        [HttpGet]
        [Route("get_cash_register_summary")]
        public IActionResult GetCashRegisterSummary([FromQuery] int year)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                List<CashRegisterSummary> list = CashClosingMiddles.EXEC_SP_GET_CASH_REGISTER_SUMMARY(connectionString, year, 0);

                return Ok(new
                {
                    list
                });
            }
            catch (Exception ex)
            {
                var fullMessage = ex.InnerException != null
                                  ? $"{ex.Message} | Original: {ex.InnerException.Message}"
                                  : ex.Message;

                _logger.LogInformation($"fullMessage == {fullMessage}");
                _logger.LogInformation($"StackTrace == {ex.StackTrace}");

                return StatusCode(500, fullMessage);
            }
        }


        [HttpGet]
        [Route("get_cash_register_closing_by_date")]
        public IActionResult GetCashRegisterClosingByDate([FromQuery] DateTime date)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                List<CashRegisterSummary> summary = CashClosingMiddles.EXEC_SP_GET_CASH_REGISTER_CLOSING_BY_DATE(connectionString, date);
                List<CashRegisterClosingByInstructorDTO> detail = CashClosingMiddles.EXEC_SP_GET_CASH_REGISTER_CLOSING_BY_INSTRUCTOR(connectionString, date);

                List<long> cierreCajaIds = [.. detail
                    .Select(x => x.CierreCajaId)
                    .Distinct()];

                List<CashRegisterClosingDetail> closeDetails = [];

                foreach(long id in cierreCajaIds)
                {
                    CashRegisterClosingDetail? closeDetail = CashClosingMiddles.EXEC_SP_GET_CASH_REGISTER_CLOSING_DETAIL_BY_CASH_ID(connectionString, id);

                    if (closeDetail != null)
                    {
                        closeDetails.Add(closeDetail);
                    }
                }

                return Ok(new
                {
                    summary,
                    detail,
                    closeDetails
                });
            }
            catch (Exception ex)
            {
                var fullMessage = ex.InnerException != null
                                  ? $"{ex.Message} | Original: {ex.InnerException.Message}"
                                  : ex.Message;

                _logger.LogInformation($"fullMessage == {fullMessage}");
                _logger.LogInformation($"StackTrace == {ex.StackTrace}");

                return StatusCode(500, fullMessage);
            }
        }

        [HttpPost]
        [Route("save_cash_register_closing")]
        public IActionResult SaveCashRegisterClosing([FromBody] SaveCashRegisterClosingDTO data)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                
                CashClosingMiddles.EXEC_TRANSACTION_CLOSE_CASH_REGISTER(connectionString, data);

                return Ok(new
                {
                    ok = true
                });
            }
            catch (Exception ex)
            {
                var fullMessage = ex.InnerException != null
                                  ? $"{ex.Message} | Original: {ex.InnerException.Message}"
                                  : ex.Message;

                _logger.LogInformation($"fullMessage == {fullMessage}");
                _logger.LogInformation($"StackTrace == {ex.StackTrace}");

                return StatusCode(500, fullMessage);
            }
        }
    }
}
