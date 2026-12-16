namespace api_egc.Models.CashClosing.DTOs
{
    public class CashRegisterClosingByInstructorDTO
    {
        public required long CierreCajaId { get; set; }

        public required long UsuarioRecibo { get; set; }

        public required string NombreInstructor { get; set; }

        public required decimal MontoPagado { get; set; }

        public required long HPPUId { get; set; }

        public required string NombreIntegrante { get; set; }

        public required string NombreEscuadra { get; set; }

        public required byte EstadoCaja { get; set; }

        public required string NombreEstadoCaja { get; set; }

        public string? Observaciones { get; set; }
    }
}
