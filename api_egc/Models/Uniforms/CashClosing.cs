namespace api_egc.Models.Uniforms
{
    public class CashClosing
    {
        public required long Id { get; set; }

        public required DateOnly FechaCaja { get; set; }

        public required long UsuarioCobro { get; set; }

        public long? UsuarioCierre { get; set; }

        public DateTime? FechaCierre { get; set; }

        public required int CantidadPagos { get; set; }

        public required decimal TotalCaja { get; set; }

        public string? Observaciones { get; set; }

        public required byte Estado { get; set; }

        public override string ToString()
        {
            return $"CashClosing {{ " +
                   $"Id = {Id}, " +
                   $"FechaCaja = {FechaCaja:yyyy-MM-dd}, " +
                   $"UsuarioCobro = {UsuarioCobro}, " +
                   $"UsuarioCierre = {(UsuarioCierre?.ToString() ?? "null")}, " +
                   $"FechaCierre = {(FechaCierre?.ToString("yyyy-MM-dd HH:mm:ss") ?? "null")}, " +
                   $"CantidadPagos = {CantidadPagos}, " +
                   $"TotalCaja = {TotalCaja:N2}, " +
                   $"Observaciones = {(Observaciones ?? "null")}, " +
                   $"Estado = {Estado} }}";
        }
    }
}
