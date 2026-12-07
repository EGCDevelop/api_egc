using api_egc.Middles;
using api_egc.Models;
using api_egc.Models.Uniforms;
using api_egc.Models.Uniforms.DTO;
using api_egc.Utils;
using Microsoft.AspNetCore.Mvc;

namespace api_egc.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController(ILogger<OrderController> logger, IConfiguration configuration) : Controller
    {
        private readonly IConfiguration _configuration = configuration;
        private readonly ILogger<OrderController> _logger = logger;

        [HttpGet]
        [Route("get_ping")]
        public IActionResult GetPing()
        {
            return Ok(new
            {
                ok = true,
                message = "GetPing ... OrderController"
            });
        }

        [HttpGet]
        [Route("get_order_by_filters")]
        public IActionResult GetOrderByFilters([FromQuery] long memberId, [FromQuery] int financialState, [FromQuery] int deliveryState)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                IntegranteDto member = AsistenciaUtils.EXEC_SP_GET_INTEGRANTE_BY_ID(connectionString, memberId);
                List<UniformOrder> data = OrderMiddles.EXEC_SP_GET_ORDER_BY_FILTERS(connectionString, memberId, financialState, deliveryState);

                return Ok(new
                {
                    ok = true,
                    member,
                    data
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
        [Route("get_order_summary")]
        public IActionResult GetOrderSummary([FromQuery] long memberId, [FromQuery] int financialState, [FromQuery] int deliveryState)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                IntegranteDto member = AsistenciaUtils.EXEC_SP_GET_INTEGRANTE_BY_ID(connectionString, memberId);
                List<OrderSummary> data = OrderMiddles.EXEC_SP_GET_ORDER_SUMMARY(connectionString, memberId, financialState, deliveryState);

                return Ok(new
                {
                    ok = true,
                    member,
                    data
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
        [Route("get_order_details")]
        public IActionResult GetOrderDetails([FromQuery] long orderId)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                List<UniformOrderDetails> data = OrderMiddles.EXEC_SP_GET_ORDER_DETAILS(connectionString, orderId);

                return Ok(new
                {
                    ok = true,
                    data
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
        [Route("save_order")]
        public IActionResult SaveOrder([FromBody] SaveOrdenDTO data)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                OrderMiddles.TRANSACTION_SAVE_ORDER(connectionString, data);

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

        [HttpPut]
        [Route("update_order_detail")]
        public IActionResult UpdateOrderDetail([FromBody] UniformOrderDetails details)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                UniformOrder order = OrderMiddles.EXEC_SP_GET_ORDER_BY_ID(connectionString, details.OrderId);
                OrderMiddles.TRANSACTION_ORDER_DETAIL(connectionString, details, order);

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

        [HttpPut]
        [Route("update_delivery_implement")]
        public IActionResult UpdateDeliveryImplement([FromBody] UpdateDeliveryDTO data)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;

                OrderMiddles.TRANSACTION_UPDATE_DELIVERY_IMPLEMENT(connectionString, data);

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

        [HttpPut]
        [Route("revert_delivery_implement")]
        public IActionResult RevertDeliveryImplement([FromBody] RevertDeliveryDTO data)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;

                OrderMiddles.TRANSACTION_REVERT_DELIVERY_IMPLEMENT(connectionString, data);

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

        [HttpGet]
        [Route("get_order_by_instructors")]
        public IActionResult GetOrderByInstructors([FromQuery] string? like, [FromQuery] string? squadId, 
            [FromQuery] byte? deliveryState, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                page = Math.Max(1, page);
                pageSize = Math.Clamp(pageSize, 1, 50);

                string search = string.IsNullOrWhiteSpace(like) ? "%" : like.ToLower();

                var (data, totalRows) = OrderMiddles.EXEC_SP_GET_ORDER_BY_INSTRUCTORS(connectionString, search, squadId, 
                    deliveryState, page, pageSize);

                return Ok(new
                {
                    ok = true,
                    list = data,
                    page,
                    pageSize,
                    totalRows,
                    totalPages = (int)Math.Ceiling(totalRows / (double)pageSize)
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
