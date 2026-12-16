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
    public class PaymentController(ILogger<PaymentController> logger, IConfiguration configuration) : Controller
    {
        private readonly ILogger<PaymentController> _logger = logger;
        private readonly IConfiguration _configuration = configuration;

        [HttpGet]
        [Route("get_ping")]
        public IActionResult GetPing()
        {
            return Ok(new
            {
                ok = true,
                message = "GetPing ... PaymentController"
            });
        }

        [HttpPost]
        [Route("save_payment")]
        public IActionResult SavePayment([FromBody] SavePaymentHistory data)
        {
            try
            {
                //_logger.LogInformation($"Payment = {data.Payment.ToString()}");
                //_logger.LogInformation($"---------------------------------------------");
                //_logger.LogInformation($"Inflow = {data.Inflow.ToString()}");
                //_logger.LogInformation($"---------------------------------------------");
                //_logger.LogInformation($"Order = {data.Order.ToString()}");
                //_logger.LogInformation($"---------------------------------------------");
                //if (data.Outflow != null)
                //{
                //    _logger.LogInformation($"Outflow = {data.Outflow.ToString()}");
                //}

                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;

                // buscamos un cierre de caja existen para un usuario
                CashClosing? cashClosing = PaymentMiddles.EXEC_SP_GET_CASH_REGISTER_CLOSING(connectionString, data.Payment.UserReceived, 
                    DateTime.Now, 1);
                
                // obtenemos el numero de pago correspondiente a la orden
                int paymentNumber = PaymentMiddles.EXEC_SP_GET_PAYMENT_NUMBER(connectionString, data.Payment.OrderId);
                paymentNumber++;
                data.Payment.PaymentNumber = paymentNumber;

                PaymentMiddles.TRANSACTION_SAVE_PAYMENT_HISTORY(connectionString, data, cashClosing);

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
        [Route("get_payment_summary")]
        public IActionResult GetPaymentSummary([FromQuery] long orderId)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                UniformOrder order = OrderMiddles.EXEC_SP_GET_ORDER_BY_ID(connectionString, orderId);
                List<IntegranteFullDTO> memberSearch = MemberUtils.EXEC_SP_GET_INTEGRANTE_FULL_DTO(connectionString, order.MemberId);
                IntegranteFullDTO member = memberSearch[0];
                List<OrderDetailSummary> details = OrderMiddles.EXEC_SP_GET_ORDER_DETAIL_SUMMARY(connectionString, orderId);
                List<PaymentHistoryDTO> paymentHistory = PaymentMiddles.EXEC_SP_GET_PAYMENT_HEADER_DTO(connectionString, orderId);

                foreach (PaymentHistoryDTO payment in paymentHistory)
                {
                    payment.Details = PaymentMiddles.EXEC_SP_GET_PAYMENT_HISTORY_DETAILS(
                        connectionString,
                        payment.Id
                    );
                }

                return Ok(new {
                    ok = true,
                    member,
                    order,
                    details,
                    paymentHistory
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
        [Route("statement_account")]
        public IActionResult GetStatementAccount([FromQuery] long orderId)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                string folder = _configuration["ExcelSettings:Folder"]!;
                string fileName = _configuration["ExcelSettings:FileName"]!;

                string filePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    folder,
                    fileName
                );

                UniformOrder order = OrderMiddles.EXEC_SP_GET_ORDER_BY_ID(connectionString, orderId);
                List<IntegranteFullDTO> memberSearch = MemberUtils.EXEC_SP_GET_INTEGRANTE_FULL_DTO(connectionString, order.MemberId);
                IntegranteFullDTO member = memberSearch[0];
                List<OrderDetailSummary> details = OrderMiddles.EXEC_SP_GET_ORDER_DETAIL_SUMMARY(connectionString, orderId);
                List<PaymentHistoryDTO> paymentHistory = PaymentMiddles.EXEC_SP_GET_PAYMENT_HEADER_DTO(connectionString, orderId);

                foreach (PaymentHistoryDTO payment in paymentHistory)
                {
                    payment.Details = PaymentMiddles.EXEC_SP_GET_PAYMENT_HISTORY_DETAILS(
                        connectionString,
                        payment.Id
                    );
                }
                byte[] pdf = StatementAccount.CreatePdf(order, member, details, paymentHistory, filePath);

                return File(pdf, "application/pdf", $"EstadoCuenta_{orderId}.pdf");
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
