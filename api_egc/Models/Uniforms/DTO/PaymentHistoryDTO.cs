namespace api_egc.Models.Uniforms.DTO
{
    public class PaymentHistoryDTO
    {
        public required long Id { get; set; }

        public required decimal MontoPagado { get; set; }

        public required decimal EfectivoRecibido { get; set; }

        public required decimal Vuelto { get; set; }

        public required DateTime FechaPagado { get; set; }

        public required int NumeroPago { get; set; }

        public string? Observaciones { get; set; }

        public required long PedidoId { get; set; }

        public required long UsuarioRecibo { get; set; }

        public required string NombreInstructorEntrega { get; set; }

        public List<PaymentHistoryDetails> Details { get; set; } = [];
    }
}
