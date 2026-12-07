using api_egc.Models.Uniforms;
using api_egc.Models.Uniforms.DTO;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Transactions;

namespace api_egc.Middles
{
    public static class OrderMiddles
    {
        public static List<UniformOrder> EXEC_SP_GET_ORDER_BY_FILTERS(string connectionString, long memberId, 
            int? FinancialState = 0, int? DeliveryState = 0)
        {
            List<UniformOrder> data = [];

            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_GET_ORDER_BY_FILTERS", connection);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@memberId", SqlDbType.BigInt).Value = memberId;
            cmd.Parameters.Add("@FinancialState", SqlDbType.TinyInt).Value = FinancialState;
            cmd.Parameters.Add("@DeliveryState", SqlDbType.TinyInt).Value = DeliveryState;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                UniformOrder order = new()
                {
                    Id = Utils.Utils.GetValue<int>(reader, "Id"),
                    GrandTotal = Utils.Utils.GetValue<decimal>(reader, "GranTotal"),
                    AmountPaid = Utils.Utils.GetValue<decimal>(reader, "MontoAbonado"),
                    AmountPending = Utils.Utils.GetValue<decimal>(reader, "MontoPendiente"),
                    MemberId = Utils.Utils.GetValue<long>(reader, "IdIntegrante"),
                    CreationDate = Utils.Utils.GetValue<DateTime>(reader, "FechaCreacion"),
                    FullDeliveryDate = Utils.Utils.GetValueNull<DateTime>(reader, "FechaEntregaCompleta"),
                    InstructorId = Utils.Utils.GetValue<long>(reader, "INSId"),
                    FinancialState = Utils.Utils.GetValue<int>(reader, "EstadoFinanciero"),
                    DeliveryState = Utils.Utils.GetValue<int>(reader, "EstadoEntrega")
                };

                data.Add(order);
            }
            
            return data;
        }

        public static List<OrderSummary> EXEC_SP_GET_ORDER_SUMMARY(string connectionString, long memberId,
            int? FinancialState = 0, int? DeliveryState = 0)
        {
            List<OrderSummary> data = [];

            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_GET_ORDER_SUMMARY", connection);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@memberId", SqlDbType.BigInt).Value = memberId;
            cmd.Parameters.Add("@FinancialState", SqlDbType.TinyInt).Value = FinancialState;
            cmd.Parameters.Add("@DeliveryState", SqlDbType.TinyInt).Value = DeliveryState;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                OrderSummary order = new()
                {
                    Id = Utils.Utils.GetValue<int>(reader, "Id"),
                    EstadoEntrega = Utils.Utils.GetValue<int>(reader, "EstadoEntrega"),
                    EstadoFinanciero = Utils.Utils.GetValue<int>(reader, "EstadoFinanciero"),
                    FechaCreacion = Utils.Utils.GetValue<DateTime>(reader, "FechaCreacion"),
                    GranTotal = Utils.Utils.GetValue<decimal>(reader, "GranTotal"),
                    IdIntegrante = Utils.Utils.GetValue<long>(reader, "IdIntegrante"),
                    Implementos = Utils.Utils.GetValueNull<int>(reader, "Implementos"),
                    MontoAbonado = Utils.Utils.GetValue<decimal>(reader, "MontoAbonado"),
                    MontoPendiente = Utils.Utils.GetValue<decimal>(reader, "MontoPendiente"),
                    NombreEstadoEntrega = Utils.Utils.GetValue<string>(reader, "NombreEstadoEntrega"),
                    NombreEstadoFinanciero = Utils.Utils.GetValue<string>(reader, "NombreEstadoFinanciero"),
                    Pagos = Utils.Utils.GetValueNull<int>(reader, "Pagos")
                };

                data.Add(order);
            }

            return data;
        }

        public static UniformOrder EXEC_SP_GET_ORDER_BY_ID(string connectionString, long orderId)
        {
            try
            {
                UniformOrder? order =  null;

                using SqlConnection connection = new(connectionString);
                connection.Open();

                using SqlCommand cmd = new("SP_GET_ORDER_BY_ID", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@orderId", SqlDbType.BigInt).Value = orderId;

                using SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    order = new()
                    {
                        Id = Utils.Utils.GetValue<int>(reader, "Id"),
                        GrandTotal = Utils.Utils.GetValue<decimal>(reader, "GranTotal"),
                        AmountPaid = Utils.Utils.GetValue<decimal>(reader, "MontoAbonado"),
                        AmountPending = Utils.Utils.GetValue<decimal>(reader, "MontoPendiente"),
                        MemberId = Utils.Utils.GetValue<long>(reader, "IdIntegrante"),
                        CreationDate = Utils.Utils.GetValue<DateTime>(reader, "FechaCreacion"),
                        FullDeliveryDate = Utils.Utils.GetValueNull<DateTime>(reader, "FechaEntregaCompleta"),
                        InstructorId = Utils.Utils.GetValue<long>(reader, "INSId"),
                        FinancialState = Utils.Utils.GetValue<int>(reader, "EstadoFinanciero"),
                        DeliveryState = Utils.Utils.GetValue<int>(reader, "EstadoEntrega")
                    };
                }

                return order!;
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"EXEC_SP_GET_ORDER_BY_ID: Error inesperado: {ex.Message}",
                    ex);
            }
        }

        public static List<UniformOrderDetails> EXEC_SP_GET_ORDER_DETAILS(string connectionString, long orderId)
        {
            List<UniformOrderDetails> data = [];

            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_GET_ORDER_DETAILS", connection);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@orderId", SqlDbType.BigInt).Value = orderId;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                UniformOrderDetails detail = new()
                {
                    Id = Utils.Utils.GetValue<int>(reader, "Id"),
                    OrderId = Utils.Utils.GetValue<long>(reader, "OrderId"),
                    UniformId = Utils.Utils.GetValue<int>(reader, "UniformId"),
                    DeliveryState = Utils.Utils.GetValue<byte>(reader, "DeliveryState"),
                    UserDelivery = Utils.Utils.GetValue<long>(reader, "UserDelivery"),
                    DeliveryDate = Utils.Utils.GetValueNull<DateTime>(reader, "DeliveryDate"),
                    DeliveryReversalComments = Utils.Utils.GetValueNull<string>(reader, "DeliveryReversalComments"),
                    StateActive = Utils.Utils.GetValue<byte>(reader, "StateActive")
                };

                data.Add(detail);
            }

            return data;
        }

        public static List<OrderDetailSummary> EXEC_SP_GET_ORDER_DETAIL_SUMMARY(string connectionString, long orderId)
        {
            List<OrderDetailSummary> data = [];

            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_GET_ORDER_DETAIL_SUMMARY", connection);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@orderId", SqlDbType.BigInt).Value = orderId;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                OrderDetailSummary detail = new()
                {
                    Id = Utils.Utils.GetValue<int>(reader, "Id"),
                    Nombre = Utils.Utils.GetValue<string>(reader, "Nombre"),
                    Precio = Utils.Utils.GetValue<decimal>(reader, "Precio"),
                    OrderId = Utils.Utils.GetValue<long>(reader, "OrderId"),
                    EstadoEntrega = Utils.Utils.GetValue<byte>(reader, "EstadoEntrega"),
                    NombreEstadoEntrega = Utils.Utils.GetValue<string>(reader, "NombreEstadoEntrega"),
                    UsuarioEntrega = Utils.Utils.GetValueNull<long>(reader, "UsuarioEntrega"),
                    NombreInstructorEntrega = Utils.Utils.GetValueNull<string>(reader, "NombreInstructorEntrega"),
                    FechaEntrega = Utils.Utils.GetValueNull<DateTime>(reader, "FechaEntrega"),
                    ComentariosReversionEntrega = Utils.Utils.GetValueNull<string>(reader, "ComentariosReversionEntrega"),
                    Estado = Utils.Utils.GetValue<byte>(reader, "Estado")
                };

                data.Add(detail);
            }

            return data;
        }

        public static void TRANSACTION_SAVE_ORDER(string connectionString, SaveOrdenDTO ordenDTO)
        {
            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                // insetamos el encabezado de una orden
                long orderId = EXEC_SP_INSERT_NEW_ORDER(connection, transaction, ordenDTO.Uniform);

                // insertamos los detalles de una orden
                foreach (UniformOrderDetails detail in ordenDTO.Details)
                {
                    detail.DeliveryState = 1;
                    detail.StateActive = 1;
                    EXEC_SP_INSERT_ORDER_DETAILS(connection, transaction, detail, orderId);
                }

                transaction.Commit();
            }
            catch (SqlException ex) 
            {
                transaction.Rollback();

                throw new Exception(
                    $"TRANSACTION_SAVE_ORDER: Error de SQL Server al crear la orden. " +
                    $"Procedimiento: {ex.Procedure}. " +
                    $"Línea: {ex.LineNumber}. " +
                    $"Error SQL #{ex.Number}: {ex.Message}",
                    ex);
            }
            catch(InvalidCastException ex)
            {
                transaction.Rollback();

                throw new Exception(
                    "TRANSACTION_SAVE_ORDER: El tipo de dato devuelto por el procedimiento " +
                    "SP_INSERT_NEW_ORDER no coincide con el esperado. " +
                    "Verifica si @InsertedID está declarado como INT o BIGINT en SQL Server.",
                    ex);
            }
            catch(Exception ex)
            {
                transaction.Rollback();

                throw new Exception(
                    $"TRANSACTION_SAVE_ORDER: Error inesperado al crear la orden: {ex.Message}",
                    ex);
            }
        }

        public static void TRANSACTION_ORDER_DETAIL(string connectionString, UniformOrderDetails details, UniformOrder order)
        {
            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                EXEC_SP_UPDATE_ORDER_DETAIL(connection, transaction, details);

                // si el estado del detalle esta entregado, cambiamos el estado de entrega del pedidos a 2 - entrega parcial
                if(details.DeliveryState == 2)
                {
                    order.DeliveryState = 2;
                    OrderMiddles.EXEC_SP_UPDATE_ORDER(connection, transaction, order);
                }

                string logMessage = $"El usuario {details.UserDelivery} entrego el implemento con id de detalle: {details.UniformId} " +
                    $"| Fecha de entrega: {details.DeliveryDate} |";
                PaymentMiddles.EXEC_SP_INSERT_PAYMENT_LOGS(connection, transaction, logMessage, details.UserDelivery);

                transaction.Commit();
            }
            catch (SqlException ex)
            {
                transaction.Rollback();

                throw new Exception(
                    $"TRANSACTION_ORDER_DETAIL: Error de SQL Server al crear la orden. " +
                    $"Procedimiento: {ex.Procedure}. " +
                    $"Línea: {ex.LineNumber}. " +
                    $"Error SQL #{ex.Number}: {ex.Message}",
                    ex);
            }
            catch (InvalidCastException ex)
            {
                transaction.Rollback();

                throw new Exception(
                    "TRANSACTION_ORDER_DETAIL: El tipo de dato devuelto por el procedimiento " +
                    "EXEC_SP_UPDATE_ORDER_DETAIL no coincide con el esperado. "+
                    ex);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                throw new Exception(
                    $"TRANSACTION_SAVE_ORDER: Error inesperado al crear la orden: {ex.Message}",
                    ex);
            }
        }

        public static long EXEC_SP_INSERT_NEW_ORDER(SqlConnection connection, SqlTransaction transaction, UniformOrder uniform)
        {
            SqlParameter outputParam = new("@InsertedID", SqlDbType.BigInt) { Direction = ParameterDirection.Output };
            using SqlCommand cmd = new("SP_INSERT_NEW_ORDER", connection, transaction);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@GranTotal", SqlDbType.Decimal).Value = uniform.GrandTotal;
            cmd.Parameters.Add("@AmountPaid", SqlDbType.Decimal).Value = uniform.AmountPaid;
            cmd.Parameters.Add("@AmountPending", SqlDbType.Decimal).Value = uniform.AmountPending;
            cmd.Parameters.Add("@MemberId", SqlDbType.BigInt).Value = uniform.MemberId;
            cmd.Parameters.Add("@CreationDate", SqlDbType.DateTime).Value = uniform.CreationDate;
            cmd.Parameters.Add("@InstructorId", SqlDbType.BigInt).Value = uniform.InstructorId;
            cmd.Parameters.Add("@FinancialState", SqlDbType.TinyInt).Value = uniform.FinancialState;
            cmd.Parameters.Add("@DeliveryState", SqlDbType.TinyInt).Value = uniform.DeliveryState;
            cmd.Parameters.Add(outputParam);

            cmd.ExecuteNonQuery();

            return (long)outputParam.Value;
        }

        public static long EXEC_SP_INSERT_ORDER_DETAILS(SqlConnection connection, SqlTransaction transaction, UniformOrderDetails details,
            long orderId)
        {
            SqlParameter outputParam = new("@InsertedID", SqlDbType.BigInt) { Direction = ParameterDirection.Output };
            using SqlCommand cmd = new("SP_INSERT_ORDER_DETAILS", connection, transaction);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@OrderId", SqlDbType.BigInt).Value = orderId;
            cmd.Parameters.Add("@UniformId", SqlDbType.Int).Value = details.UniformId;
            cmd.Parameters.Add("@DeliveryState", SqlDbType.TinyInt).Value = details.DeliveryState;
            cmd.Parameters.Add("@UserDelivery", SqlDbType.BigInt).Value = details.UserDelivery == 0 ? DBNull.Value : details.UserDelivery;
            cmd.Parameters.Add("@DeliveryReversalComments", SqlDbType.NVarChar, -1).Value = string.IsNullOrEmpty(details.DeliveryReversalComments) ? DBNull.Value : details.DeliveryDate;
            cmd.Parameters.Add("@StateActive", SqlDbType.TinyInt).Value = details.StateActive;
            cmd.Parameters.Add(outputParam);

            cmd.ExecuteNonQuery();

            return (long)outputParam.Value;
        }

        public static void EXEC_SP_UPDATE_ORDER(SqlConnection connection, SqlTransaction transaction, UniformOrder order)
        {
            using SqlCommand cmd = new("SP_UPDATE_ORDER", connection, transaction);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@OrderId", SqlDbType.BigInt).Value = order.Id;
            cmd.Parameters.Add("@AmountPaid", SqlDbType.Decimal).Value = order.AmountPaid;
            cmd.Parameters.Add("@AmountPending", SqlDbType.Decimal).Value = order.AmountPending;
            cmd.Parameters.Add("@FullDeliveryDate", SqlDbType.DateTime).Value = (object?)order.FullDeliveryDate ?? DBNull.Value;
            cmd.Parameters.Add("@FinancialState", SqlDbType.TinyInt).Value = order.FinancialState;
            cmd.Parameters.Add("@DeliveryState", SqlDbType.TinyInt).Value = order.DeliveryState;

            cmd.ExecuteNonQuery();
        }

        public static void EXEC_SP_UPDATE_ORDER_DETAIL(SqlConnection connection, SqlTransaction transaction, UniformOrderDetails details)
        {
            using SqlCommand cmd = new("SP_UPDATE_ORDER_DETAIL", connection, transaction);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.BigInt).Value = details.Id;
            cmd.Parameters.Add("@DeliveryState", SqlDbType.TinyInt).Value = details.DeliveryState;
            cmd.Parameters.Add("@UserDelivery", SqlDbType.BigInt).Value = details.UserDelivery == 0 ? DBNull.Value : details.UserDelivery;
            cmd.Parameters.Add("@DeliveryDate", SqlDbType.DateTime).Value = details.DeliveryDate;
            cmd.Parameters.Add("@DeliveryReversalComments", SqlDbType.NVarChar, -1).Value = string.IsNullOrEmpty(details.DeliveryReversalComments) ? DBNull.Value : details.DeliveryReversalComments;
            cmd.Parameters.Add("@StateActive", SqlDbType.TinyInt).Value = details.StateActive;

            cmd.ExecuteNonQuery();
        }

        public static void TRANSACTION_UPDATE_DELIVERY_IMPLEMENT(string connectionString, UpdateDeliveryDTO data)
        {
            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                UniformOrderDetails details = new()
                {
                    Id = data.OrderDetail.Id,
                    DeliveryDate = data.OrderDetail.FechaEntrega,
                    DeliveryReversalComments = data.OrderDetail.ComentariosReversionEntrega,
                    DeliveryState = data.OrderDetail.EstadoEntrega,
                    OrderId = data.OrderDetail.OrderId,
                    UserDelivery = (long)data.OrderDetail.UsuarioEntrega!,
                    UniformId = 0,
                    StateActive = 1
                };

                EXEC_SP_UPDATE_ORDER(connection, transaction, data.UniformOrder);
                EXEC_SP_UPDATE_ORDER_DETAIL(connection, transaction, details);

                string logMessage = $"El usuario | {details.UserDelivery} {data.OrderDetail.NombreInstructorEntrega}| entrego el implemento : {data.OrderDetail.Nombre} " +
                    $"| Fecha de entrega: {details.DeliveryDate} |";
                PaymentMiddles.EXEC_SP_INSERT_PAYMENT_LOGS(connection, transaction, logMessage, details.UserDelivery);

                transaction.Commit();
            }
            catch (SqlException ex)
            {
                transaction.Rollback();

                throw new Exception(
                    $"TRANSACTION_UPDATE_DELIVERY_IMPLEMENT: Error de SQL Server. " +
                    $"Procedimiento: {ex.Procedure}. " +
                    $"Línea: {ex.LineNumber}. " +
                    $"Error SQL #{ex.Number}: {ex.Message}",
                    ex);
            }
            catch (InvalidCastException ex)
            {
                transaction.Rollback();

                throw new Exception(
                    "TRANSACTION_UPDATE_DELIVERY_IMPLEMENT: El tipo de dato devuelto por el procedimiento " +
                    "EXEC_SP_UPDATE_ORDER_DETAIL no coincide con el esperado. " +
                    ex);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                throw new Exception(
                    $"TRANSACTION_UPDATE_DELIVERY_IMPLEMENT: Error inesperado al actualizar orden: {ex.Message}",
                    ex);
            }
        }

        public static void TRANSACTION_REVERT_DELIVERY_IMPLEMENT(string connectionString, RevertDeliveryDTO data)
        {
            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                UniformOrderDetails details = new()
                {
                    Id = data.OrderDetail.Id,
                    DeliveryDate = data.OrderDetail.FechaEntrega,
                    DeliveryReversalComments = data.OrderDetail.ComentariosReversionEntrega,
                    DeliveryState = data.OrderDetail.EstadoEntrega,
                    OrderId = data.OrderDetail.OrderId,
                    UserDelivery = (long)data.OrderDetail.UsuarioEntrega!,
                    UniformId = 0,
                    StateActive = 1
                };

                EXEC_SP_UPDATE_ORDER(connection, transaction, data.UniformOrder);
                EXEC_SP_UPDATE_ORDER_DETAIL(connection, transaction, details);

                string logMessage = $"El usuario | {data.UserId} - {data.UserName}| realizó la reversión de entrega para el implemento : {data.OrderDetail.Nombre} " +
                    $"| Fecha de reversión: {DateTime.Now} | Comentario: {data.OrderDetail.ComentariosReversionEntrega}";

                PaymentMiddles.EXEC_SP_INSERT_PAYMENT_LOGS(connection, transaction, logMessage, data.UserId);

                transaction.Commit();
            }
            catch (SqlException ex)
            {
                transaction.Rollback();

                throw new Exception(
                    $"TRANSACTION_REVERT_DELIVERY_IMPLEMENT: Error de SQL Server. " +
                    $"Procedimiento: {ex.Procedure}. " +
                    $"Línea: {ex.LineNumber}. " +
                    $"Error SQL #{ex.Number}: {ex.Message}",
                    ex);
            }
            catch (InvalidCastException ex)
            {
                transaction.Rollback();

                throw new Exception(
                    "TRANSACTION_REVERT_DELIVERY_IMPLEMENT: El tipo de dato devuelto por el procedimiento " +
                    "EXEC_SP_UPDATE_ORDER_DETAIL no coincide con el esperado. " +
                    ex);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                throw new Exception(
                    $"TRANSACTION_REVERT_DELIVERY_IMPLEMENT: Error inesperado al actualizar orden: {ex.Message}",
                    ex);
            }
        }

        public static (List<OrderByInstructorsDTO>, int TotalRows) EXEC_SP_GET_ORDER_BY_INSTRUCTORS(string connectionString,
            string like, string? squadId, byte? deliveryState = 0, int page = 1, int pageSize = 10)
        {
            List<OrderByInstructorsDTO> data = [];
            int totalRows = 0;

            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_GET_ORDER_BY_INSTRUCTORS", connection);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IdEscuadra", SqlDbType.NVarChar, -1).Value = (object?)squadId ?? DBNull.Value;
            cmd.Parameters.Add("@Like", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(like) ? DBNull.Value : like;
            cmd.Parameters.Add("@deliveryState", SqlDbType.TinyInt).Value = deliveryState;
            cmd.Parameters.Add("@Page", SqlDbType.Int).Value = page;
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                if(totalRows == 0)
                {
                    totalRows = Utils.Utils.GetValue<int>(reader, "TotalRows");
                }

                OrderByInstructorsDTO order = new()
                {
                    IdPedido = Utils.Utils.GetValue<long>(reader, "IdPedido"),
                    GranTotal = Utils.Utils.GetValue<decimal>(reader, "GranTotal"),
                    MontoAbonado = Utils.Utils.GetValue<decimal>(reader, "MontoAbonado"),
                    MontoPendiente = Utils.Utils.GetValue<decimal>(reader, "MontoPendiente"),
                    FechaCreacion = Utils.Utils.GetValue<DateTime>(reader, "FechaCreacion"),
                    FechaEntregaCompleta = Utils.Utils.GetValueNull<DateTime>(reader, "FechaEntregaCompleta"),
                    IdInstructor = Utils.Utils.GetValue<long>(reader, "IdInstructor"),
                    NombreInstructor = Utils.Utils.GetValue<string>(reader, "NombreInstructor"),
                    ApellidoInstructor = Utils.Utils.GetValue<string>(reader, "ApellidoInstructor"),
                    EstadoFinanciero = Utils.Utils.GetValue<byte>(reader, "EstadoFinanciero"),
                    NombreEstadoFinanciero = Utils.Utils.GetValue<string>(reader, "NombreEstadoFinanciero"),
                    EstadoEntrega = Utils.Utils.GetValue<byte>(reader, "EstadoEntrega"),
                    NombreEstadoEntrega = Utils.Utils.GetValue<string>(reader, "NombreEstadoEntrega"),
                    IdIntegrante = Utils.Utils.GetValue<long>(reader, "IdIntegrante"),
                    Nombres = Utils.Utils.GetValue<string>(reader, "Nombres"),
                    Apellidos = Utils.Utils.GetValue<string>(reader, "Apellidos"),
                    EsNuevo = Utils.Utils.GetValue<byte>(reader, "EsNuevo"),
                    IdEscuadra = Utils.Utils.GetValue<long>(reader, "IdEscuadra"),
                    NombreEscuadra = Utils.Utils.GetValue<string>(reader, "NombreEscuadra")

                };

                data.Add(order);
            }

            return (data, totalRows);
        }
    }
}
