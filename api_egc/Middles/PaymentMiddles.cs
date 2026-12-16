using api_egc.Models.Uniforms;
using api_egc.Models.Uniforms.DTO;
using Microsoft.Data.SqlClient;
using System.Data;

namespace api_egc.Middles
{
    public static class PaymentMiddles
    {

        public static List<PaymentHistoryDTO> EXEC_SP_GET_PAYMENT_HEADER_DTO(string connectionString, long orderId)
        {
            List<PaymentHistoryDTO> data = [];

            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_GET_PAYMENT_HEADER_DTO", connection);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@orderId", SqlDbType.BigInt).Value = orderId;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                PaymentHistoryDTO detail = new()
                {
                    Id = Utils.Utils.GetValue<int>(reader, "Id"),
                    MontoPagado = Utils.Utils.GetValue<decimal>(reader, "MontoPagado"),
                    EfectivoRecibido = Utils.Utils.GetValue<decimal>(reader, "EfectivoRecibido"),
                    Vuelto = Utils.Utils.GetValue<decimal>(reader, "Vuelto"),
                    FechaPagado = Utils.Utils.GetValue<DateTime>(reader, "FechaPagado"),
                    NumeroPago = Utils.Utils.GetValue<int>(reader, "NumeroPago"),
                    Observaciones = Utils.Utils.GetValueNull<string>(reader, "Observaciones"),
                    PedidoId = Utils.Utils.GetValueNull<long>(reader, "PedidoId"),
                    UsuarioRecibo = Utils.Utils.GetValueNull<long>(reader, "UsuarioRecibo"),
                    NombreInstructorEntrega = Utils.Utils.GetValueNull<string>(reader, "NombreInstructorEntrega")
                };

                data.Add(detail);
            }

            return data;
        }

        public static List<PaymentHistoryDetails> EXEC_SP_GET_PAYMENT_HISTORY_DETAILS(string connectionString, long historialId)
        {
            List<PaymentHistoryDetails> data = [];

            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_GET_PAYMENT_HISTORY_DETAILS", connection);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@historialId", SqlDbType.BigInt).Value = historialId;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                PaymentHistoryDetails detail = new()
                {
                    Id = Utils.Utils.GetValue<int>(reader, "Id"),
                    PaymentHistoryId = Utils.Utils.GetValue<long>(reader, "PaymentHistoryId"),
                    TypeMovement = Utils.Utils.GetValue<byte>(reader, "TypeMovement"),
                    NumberOneBills = Utils.Utils.GetValue<int>(reader, "NumberOneBills"),
                    NumberFiveBills = Utils.Utils.GetValue<int>(reader, "NumberFiveBills"),
                    NumberTenBills = Utils.Utils.GetValue<int>(reader, "NumberTenBills"),
                    NumberTwentyBills = Utils.Utils.GetValue<int>(reader, "NumberTwentyBills"),
                    NumberFiftyBills = Utils.Utils.GetValue<int>(reader, "NumberFiftyBills"),
                    NumberOneHundredBills = Utils.Utils.GetValue<int>(reader, "NumberOneHundredBills"),
                    TwoHundredBills = Utils.Utils.GetValue<int>(reader, "TwoHundredBills")

                };

                data.Add(detail);
            }

            return data;
        }

        public static int EXEC_SP_GET_PAYMENT_NUMBER(string connectionString, long orderId)
        {
            try
            {
                using SqlConnection connection = new(connectionString);
                connection.Open();
                
                using SqlCommand cmd = new("SP_GET_PAYMENT_NUMBER", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@orderId", SqlDbType.BigInt).Value = orderId;

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    return 0;
                }

                return Convert.ToInt32(result);
            } catch(SqlException ex)
            {
                throw new Exception(
                    $"EXEC_SP_GET_PAYMENT_NUMBER: Error de SQL Server al crear la orden. " +
                    $"Procedimiento: {ex.Procedure}. " +
                    $"Línea: {ex.LineNumber}. " +
                    $"Error SQL #{ex.Number}: {ex.Message}",
                    ex);
            } catch(Exception ex)
            {
                throw new Exception(
                    $"EXEC_SP_GET_PAYMENT_NUMBER: Error inesperado al crear la orden: {ex.Message}",
                    ex);
            }
        }

        public static CashClosing? EXEC_SP_GET_CASH_REGISTER_CLOSING(string connectionString, long instructorId, DateTime date, 
            byte state = 0)
        {
            try
            {
                using SqlConnection connection = new(connectionString);
                connection.Open();

                using SqlCommand cmd = new("SP_GET_CASH_REGISTER_CLOSING", connection);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@instructorId", SqlDbType.BigInt).Value = instructorId;
                cmd.Parameters.Add("@date", SqlDbType.VarChar, 8).Value = date.ToString("yyyyMMdd");
                cmd.Parameters.Add("@state", SqlDbType.TinyInt).Value = state;
                
                using SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    return null;
                }

                CashClosing cashClosing = new()
                {
                    Id = Utils.Utils.GetValue<long>(reader, "Id"),
                    FechaCaja = DateOnly.FromDateTime(Utils.Utils.GetValue<DateTime>(reader, "FechaCaja")),
                    UsuarioCobro = Utils.Utils.GetValue<long>(reader, "UsuarioCobro"),
                    UsuarioCierre = Utils.Utils.GetValueNull<long>(reader, "UsuarioCierre"),
                    FechaCierre = Utils.Utils.GetDateValueNull<DateTime>(reader, "FechaCierre"),
                    CantidadPagos = Utils.Utils.GetValue<int>(reader, "CantidadPagos"),
                    TotalCaja = Utils.Utils.GetValue<decimal>(reader, "TotalCaja"),
                    Observaciones = Utils.Utils.GetValueNull<string>(reader, "Observaciones"),
                    Estado = Utils.Utils.GetValue<byte>(reader, "Estado")
                };

                return cashClosing;
            }
            catch (SqlException ex)
            {
                throw new Exception(
                    $"EXEC_SP_GET_CASH_REGISTER_CLOSING: Error de SQL Server. " +
                    $"Procedimiento: {ex.Procedure}. " +
                    $"Línea: {ex.LineNumber}. " +
                    $"Error SQL #{ex.Number}: {ex.Message}",
                    ex);
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"EXEC_SP_GET_CASH_REGISTER_CLOSING: Error inesperado: {ex.Message}",
                    ex);
            }
        }


        public static void TRANSACTION_SAVE_PAYMENT_HISTORY(string connectionString, SavePaymentHistory data, CashClosing? cashClosing)
        {
            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                // si es null y no existe un registro de caja abierta -> creamos una 
                if (cashClosing == null)
                {
                    cashClosing = new()
                    {
                        Id = 0,
                        CantidadPagos = 1,
                        Estado = 1,
                        FechaCaja = DateOnly.FromDateTime(DateTime.Now),
                        FechaCierre = null,
                        Observaciones = null,
                        TotalCaja = data.Payment.PaidAmount,
                        UsuarioCobro = data.Payment.UserReceived,
                        UsuarioCierre = null
                    };
                    data.Payment.CashClosingId = EXEC_SP_INSERT_CASH_REGISTER_CLOSING(connection, transaction, cashClosing);
                } else
                {
                    cashClosing.CantidadPagos++;
                    cashClosing.TotalCaja += data.Payment.PaidAmount;
                    data.Payment.CashClosingId = cashClosing.Id;

                    EXEC_SP_UPDATE_CASH_REGISTER_CLOSING(connection, transaction, cashClosing);
                }

                // insertamos el encabezado de un pago
                long paymentHistoryId = EXEC_SP_INSERT_PAYMENT_HISTORY(connection, transaction, data.Payment);

                // insertamos el registro de entrada de dinero
                data.Inflow.PaymentHistoryId = paymentHistoryId;
                EXEC_SP_INSERT_PAYMENT_HISTORY_DETAILS(connection, transaction, data.Inflow);

                // insertamos el registro de salida de dinero
                if(data.Outflow != null)
                {
                    data.Outflow.PaymentHistoryId = paymentHistoryId;
                    EXEC_SP_INSERT_PAYMENT_HISTORY_DETAILS(connection, transaction, data.Outflow);
                }

                decimal newAmountPaid = data.Order.AmountPaid + data.Payment.PaidAmount;
                decimal newAmountPending = data.Order.AmountPending - data.Payment.PaidAmount;
                data.Order.AmountPaid = newAmountPaid;
                data.Order.AmountPending = newAmountPending;
                data.Order.FinancialState = data.Order.AmountPending == 0 ? 3 : 2;

                OrderMiddles.EXEC_SP_UPDATE_ORDER(connection, transaction, data.Order);

                string fullLogMessage = Utils.Utils.BuildPaymentHistoryDescription(data);
                EXEC_SP_INSERT_PAYMENT_LOGS(connection, transaction, fullLogMessage, data.Payment.UserReceived);

                transaction.Commit();
            }
            catch (SqlException ex)
            {
                transaction.Rollback();

                throw new Exception(
                    $"TRANSACTION_SAVE_PAYMENT_HISTORY: Error de SQL Server al crear la orden. " +
                    $"Procedimiento: {ex.Procedure}. " +
                    $"Línea: {ex.LineNumber}. " +
                    $"Error SQL #{ex.Number}: {ex.Message}",
                    ex);
            }
            catch (InvalidCastException ex)
            {
                transaction.Rollback();

                throw new Exception(
                    "TRANSACTION_SAVE_PAYMENT_HISTORY: El tipo de dato devuelto por el procedimiento " +
                    "SP_INSERT_NEW_ORDER no coincide con el esperado. " +
                    "Verifica si @InsertedID está declarado como INT o BIGINT en SQL Server.",
                    ex);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                throw new Exception(
                    $"TRANSACTION_SAVE_PAYMENT_HISTORY: Error inesperado al crear la orden: {ex.Message}",
                    ex);
            }
        }

        public static long EXEC_SP_INSERT_PAYMENT_HISTORY(SqlConnection connection, SqlTransaction transaction, PaymentHistory history)
        {
            SqlParameter outputParam = new("@InsertedID", SqlDbType.BigInt) { Direction = ParameterDirection.Output };
            using SqlCommand cmd = new("SP_INSERT_PAYMENT_HISTORY", connection, transaction);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@PaidAmount", SqlDbType.Decimal).Value = history.PaidAmount;
            cmd.Parameters.Add("@CashReceived", SqlDbType.Decimal).Value = history.CashReceived;
            cmd.Parameters.Add("@ChancheMoney", SqlDbType.Decimal).Value = history.ChancheMoney;
            cmd.Parameters.Add("@PaidDate", SqlDbType.DateTime).Value = history.PaidDate;
            cmd.Parameters.Add("@PaymentNumber", SqlDbType.SmallInt).Value = history.PaymentNumber;
            cmd.Parameters.Add("@Observations", SqlDbType.NVarChar, -1).Value = string.IsNullOrEmpty(history.Observations) ? DBNull.Value : history.Observations;
            cmd.Parameters.Add("@OrderId", SqlDbType.BigInt).Value = history.OrderId;
            cmd.Parameters.Add("@UserReceived", SqlDbType.BigInt).Value = history.UserReceived;
            cmd.Parameters.Add("@CashClosingId", SqlDbType.BigInt).Value = history.CashClosingId;
            cmd.Parameters.Add(outputParam);

            cmd.ExecuteNonQuery();

            return (long)outputParam.Value;
        }

        public static void EXEC_SP_INSERT_PAYMENT_HISTORY_DETAILS(SqlConnection connection, SqlTransaction transaction, PaymentHistoryDetails detail)
        {
            using SqlCommand cmd = new("SP_INSERT_PAYMENT_HISTORY_DETAILS", connection, transaction);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@PaymentHistoryId", SqlDbType.BigInt).Value = detail.PaymentHistoryId;
            cmd.Parameters.Add("@TypeMovement", SqlDbType.TinyInt).Value = detail.TypeMovement;
            cmd.Parameters.Add("@NumberOneBills", SqlDbType.Int).Value = detail.NumberOneBills;
            cmd.Parameters.Add("@NumberFiveBills", SqlDbType.Int).Value = detail.NumberFiveBills;
            cmd.Parameters.Add("@NumberTenBills", SqlDbType.Int).Value = detail.NumberTenBills;
            cmd.Parameters.Add("@NumberTwentyBills", SqlDbType.Int).Value = detail.NumberTwentyBills;
            cmd.Parameters.Add("@NumberFiftyBills", SqlDbType.Int).Value = detail.NumberFiftyBills;
            cmd.Parameters.Add("@NumberOneHundredBills", SqlDbType.Int).Value = detail.NumberOneHundredBills;
            cmd.Parameters.Add("@TwoHundredBills", SqlDbType.Int).Value = detail.TwoHundredBills;

            cmd.ExecuteNonQuery();
        }

        public static void EXEC_SP_INSERT_PAYMENT_LOGS(SqlConnection connection, SqlTransaction transaction, string action, long instructorId)
        {
            using SqlCommand cmd = new("SP_INSERT_PAYMENT_LOGS", connection, transaction);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Action", SqlDbType.NVarChar, -1).Value = action;
            cmd.Parameters.Add("@ActionUserId", SqlDbType.BigInt).Value = instructorId;

            cmd.ExecuteNonQuery();
        }


        public static long EXEC_SP_INSERT_CASH_REGISTER_CLOSING(SqlConnection connection, SqlTransaction transaction, CashClosing cashClosing)
        {
            SqlParameter outputParam = new("@InsertedID", SqlDbType.BigInt)
            {
                Direction = ParameterDirection.Output
            };

            using SqlCommand cmd = new("SP_INSERT_CASH_REGISTER_CLOSING",connection,transaction);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@InstructorId", SqlDbType.BigInt).Value = cashClosing.UsuarioCobro;

            cmd.Parameters.Add("@CashDate", SqlDbType.Date).Value = cashClosing.FechaCaja.ToDateTime(TimeOnly.MinValue);

            cmd.Parameters.Add("@PaymentCount", SqlDbType.Int).Value = cashClosing.CantidadPagos;

            cmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = cashClosing.TotalCaja;
            cmd.Parameters["@TotalAmount"].Precision = 18;
            cmd.Parameters["@TotalAmount"].Scale = 2;

            cmd.Parameters.Add("@Observations", SqlDbType.VarChar, 500).Value = string.IsNullOrWhiteSpace(cashClosing.Observaciones) ? DBNull.Value: cashClosing.Observaciones;

            cmd.Parameters.Add("@state", SqlDbType.TinyInt).Value = cashClosing.Estado;

            cmd.Parameters.Add(outputParam);

            cmd.ExecuteNonQuery();

            return (long)outputParam.Value;
        }



        public static void EXEC_SP_UPDATE_CASH_REGISTER_CLOSING(SqlConnection connection, SqlTransaction transaction, CashClosing cashClosing)
        {
            using SqlCommand cmd = new("SP_UPDATE_CASH_REGISTER_CLOSING",connection,transaction);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.BigInt).Value = cashClosing.Id;
            
            cmd.Parameters.Add("@UserClosing", SqlDbType.BigInt).Value =
                cashClosing.UsuarioCierre != 0
                    ? cashClosing.UsuarioCierre
                    : DBNull.Value;

            cmd.Parameters.Add("@ClosingDate", SqlDbType.DateTime).Value = (object?)cashClosing.FechaCierre ?? DBNull.Value;
            cmd.Parameters.Add("@PaymentCount", SqlDbType.Int).Value =
                cashClosing.CantidadPagos;

            SqlParameter totalAmountParam = new(
                "@TotalAmount", SqlDbType.Decimal)
            {
                Precision = 18,
                Scale = 2,
                Value = cashClosing.TotalCaja
            };

            cmd.Parameters.Add(totalAmountParam);

            cmd.Parameters.Add("@Observations", SqlDbType.VarChar, 500).Value =
                string.IsNullOrWhiteSpace(cashClosing.Observaciones)
                    ? DBNull.Value
                    : cashClosing.Observaciones;

            cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value =
                cashClosing.Estado;

            cmd.ExecuteNonQuery();
        }


    }
}
