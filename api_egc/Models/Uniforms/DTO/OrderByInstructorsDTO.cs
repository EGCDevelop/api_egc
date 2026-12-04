namespace api_egc.Models.Uniforms.DTO
{
    public class OrderByInstructorsDTO
    {
        public required long IdPedido { get; set; }

        public required decimal GranTotal { get; set; }

        public required decimal MontoAbonado { get; set; }

        public required decimal MontoPendiente { get; set; }

        public required DateTime FechaCreacion { get; set; }

        public DateTime? FechaEntregaCompleta { get; set; }

        public required long IdInstructor { get; set; }

        public required string NombreInstructor { get; set; }

        public required string ApellidoInstructor { get; set; }

        public required byte EstadoFinanciero { get; set; }

        public required string NombreEstadoFinanciero { get; set; }

        public required byte EstadoEntrega { get; set; }

        public required string NombreEstadoEntrega { get; set; }

        public required long IdIntegrante { get; set; }

        public required string Nombres { get; set; }

        public required string Apellidos { get; set; }

        public required byte EsNuevo { get; set; }

        public required long IdEscuadra { get; set; }

        public required string NombreEscuadra { get; set; }

    }
}
