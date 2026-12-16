using api_egc.Models.CashClosing;
using api_egc.Models.CashClosing.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

namespace api_egc.Middles
{
    public static class CashClosingMiddles
    {
        public static List<CashRegisterSummary> EXEC_SP_GET_CASH_REGISTER_SUMMARY(string connectionString, int year, byte state = 0)
        {
            List<CashRegisterSummary> data = [];

            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_GET_CASH_REGISTER_SUMMARY", connection);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@state", SqlDbType.TinyInt).Value = state;
            cmd.Parameters.Add("@year", SqlDbType.Int).Value = year;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                CashRegisterSummary cash = new()
                {
                    FechaCaja = DateOnly.FromDateTime(Utils.Utils.GetValue<DateTime>(reader, "FechaCaja")),
                    TotalUsuarios = Utils.Utils.GetValue<int>(reader, "TotalUsuarios"),
                    CantidadPagos = Utils.Utils.GetValue<int>(reader, "CantidadPagos"),
                    TotalRecaudado = Utils.Utils.GetValue<decimal>(reader, "TotalRecaudado"),
                    Estado = Utils.Utils.GetValue<byte>(reader, "Estado"),
                    TotalCajasCerradas = Utils.Utils.GetValue<int>(reader, "TotalCajasCerradas"),
                    TotalCajasPendientes = Utils.Utils.GetValue<int>(reader, "TotalCajasPendientes")

                };

                data.Add(cash);
            }

            return data;
        }

        public static List<CashRegisterSummary> EXEC_SP_GET_CASH_REGISTER_CLOSING_BY_DATE(string connectionString, DateTime date)
        {
            List<CashRegisterSummary> data = [];

            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_GET_CASH_REGISTER_CLOSING_BY_DATE", connection);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@date", SqlDbType.VarChar, 8).Value = date.ToString("yyyyMMdd");

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                CashRegisterSummary cash = new()
                {
                    FechaCaja = DateOnly.FromDateTime(Utils.Utils.GetValue<DateTime>(reader, "FechaCaja")),
                    TotalUsuarios = Utils.Utils.GetValue<int>(reader, "TotalUsuarios"),
                    CantidadPagos = Utils.Utils.GetValue<int>(reader, "CantidadPagos"),
                    TotalRecaudado = Utils.Utils.GetValue<decimal>(reader, "TotalRecaudado"),
                    Estado = Utils.Utils.GetValue<byte>(reader, "Estado"),
                    TotalCajasCerradas = Utils.Utils.GetValue<int>(reader, "TotalCajasCerradas"),
                    TotalCajasPendientes = Utils.Utils.GetValue<int>(reader, "TotalCajasPendientes")

                };

                data.Add(cash);
            }

            return data;
        }

        public static List<CashRegisterClosingByInstructorDTO> EXEC_SP_GET_CASH_REGISTER_CLOSING_BY_INSTRUCTOR(string connectionString, DateTime date)
        {
            List<CashRegisterClosingByInstructorDTO> data = [];

            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_GET_CASH_REGISTER_CLOSING_BY_INSTRUCTOR", connection);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@date", SqlDbType.VarChar, 8).Value = date.ToString("yyyyMMdd");

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                CashRegisterClosingByInstructorDTO cash = new()
                {
                    CierreCajaId = Utils.Utils.GetValue<long>(reader, "CierreCajaId"),
                    UsuarioRecibo = Utils.Utils.GetValue<long>(reader, "UsuarioRecibo"),
                    NombreInstructor = Utils.Utils.GetValue<string>(reader, "NombreInstructor"),
                    MontoPagado = Utils.Utils.GetValue<decimal>(reader, "MontoPagado"),
                    HPPUId = Utils.Utils.GetValue<long>(reader, "HPPUId"),
                    NombreIntegrante = Utils.Utils.GetValue<string>(reader, "NombreIntegrante"),
                    NombreEscuadra = Utils.Utils.GetValue<string>(reader, "NombreEscuadra"),
                    EstadoCaja = Utils.Utils.GetValue<byte>(reader, "EstadoCaja"),
                    NombreEstadoCaja = Utils.Utils.GetValue<string>(reader, "NombreEstadoCaja"),
                    Observaciones = Utils.Utils.GetValueNull<string>(reader, "Observaciones"),
                };

                data.Add(cash);
            }

            return data;
        }

        public static void EXEC_TRANSACTION_CLOSE_CASH_REGISTER(string connectionString, SaveCashRegisterClosingDTO data)
        {
            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                CashRegisterClosingDetail cashDataDetails = Utils.Utils.MapearBilletes(data.Billetes)!;
                cashDataDetails.ClosingId = data.CierreCajaId;

                // realizamos el cierre de caja de un usuario usando el id de cierre de caja
                EXEC_SP_UPDATE_CLOSE_CASH_REGISTER_CLOSING(connection, transaction, data.CierreCajaId, data.UserCloseCashRegister,
                    data.Comentario);

                // insertamos el detalle de lo recibido al cerrar la caja
                EXEC_SP_INSERT_CASH_CLOSING_REGISTER_DETAIL(connection, transaction, cashDataDetails);

                transaction.Commit();
            }
            catch (SqlException ex)
            {
                transaction.Rollback();

                throw new Exception(
                    $"EXEC_TRANSACTION_CLOSE_CASH_REGISTER: Error de SQL Server. " +
                    $"Procedimiento: {ex.Procedure}. " +
                    $"Línea: {ex.LineNumber}. " +
                    $"Error SQL #{ex.Number}: {ex.Message}",
                    ex);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                throw new Exception(
                    $"EXEC_TRANSACTION_CLOSE_CASH_REGISTER: Error inesperado al crear la orden: {ex.Message}",
                    ex);
            }
        }

        public static void EXEC_SP_UPDATE_CLOSE_CASH_REGISTER_CLOSING(SqlConnection connection, SqlTransaction transaction,
            long CierreCajaId, long UserClosing, string? Observations)
        {
            using SqlCommand cmd = new("SP_UPDATE_CLOSE_CASH_REGISTER_CLOSING", connection, transaction);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.BigInt).Value = CierreCajaId;
            cmd.Parameters.Add("@UserClosing", SqlDbType.BigInt).Value = UserClosing;
            cmd.Parameters.Add("@ClosingDate", SqlDbType.DateTime).Value = DateTime.Now;
            cmd.Parameters.Add("@Observations", SqlDbType.VarChar, -1).Value = string.IsNullOrWhiteSpace(Observations)
                    ? DBNull.Value
                    : Observations;
            cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = 2;

            cmd.ExecuteNonQuery();
        }

        public static void EXEC_SP_INSERT_CASH_CLOSING_REGISTER_DETAIL(SqlConnection connection, SqlTransaction transaction,
            CashRegisterClosingDetail details)
        {
            using SqlCommand cmd = new("SP_INSERT_CASH_CLOSING_REGISTER_DETAIL", connection, transaction);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CashClosingId", SqlDbType.BigInt).Value = details.ClosingId;
            cmd.Parameters.Add("@NumberOneBills", SqlDbType.SmallInt).Value = details.NumberOneBills;
            cmd.Parameters.Add("@NumberFiveBills", SqlDbType.SmallInt).Value = details.NumberFiveBills;
            cmd.Parameters.Add("@NumberTenBills", SqlDbType.SmallInt).Value = details.NumberTenBills;
            cmd.Parameters.Add("@NumberTwentyBills", SqlDbType.SmallInt).Value = details.NumberTwentyBills;
            cmd.Parameters.Add("@NumberFiftyBills", SqlDbType.SmallInt).Value = details.NumberFiftyBills;
            cmd.Parameters.Add("@NumberOneHundredBills", SqlDbType.SmallInt).Value = details.NumberOneHundredBills;
            cmd.Parameters.Add("@TwoHundredBills", SqlDbType.SmallInt).Value = details.TwoHundredBills;

            cmd.ExecuteNonQuery();
        }

        public static CashRegisterClosingDetail? EXEC_SP_GET_CASH_REGISTER_CLOSING_DETAIL_BY_CASH_ID(string connectionString, long cashCloseId)
        {
            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_GET_CASH_REGISTER_CLOSING_DETAIL_BY_CASH_ID", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@id", SqlDbType.BigInt).Value = cashCloseId;

            using SqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            CashRegisterClosingDetail cash = new() { 
                Id = Utils.Utils.GetValue<long>(reader, "Id"),
                ClosingId = Utils.Utils.GetValue<long>(reader, "CCId"),
                NumberOneBills = Utils.Utils.GetValue<int>(reader, "CantidadBilletesUno"),
                NumberFiveBills = Utils.Utils.GetValue<int>(reader, "CantidadBilletesCinco"),
                NumberTenBills = Utils.Utils.GetValue<int>(reader, "CantidadBilletesDiez"),
                NumberTwentyBills = Utils.Utils.GetValue<int>(reader, "CantidadBilletesVeinte"),
                NumberFiftyBills = Utils.Utils.GetValue<int>(reader, "CantidadBilletesCincuenta"),
                NumberOneHundredBills = Utils.Utils.GetValue<int>(reader, "CantidadBilletesCien"),
                TwoHundredBills = Utils.Utils.GetValue<int>(reader, "CantidadBilletesDocientos"),
            };

            return cash;
        }
    }
}
