namespace api_egc.Models.Uniforms.DTO
{
    public class OrderDetailSummary
    {
        public required long Id { get; set; }

        public required string Nombre { get; set; }

        public required decimal Precio { get; set; }

        public required long OrderId { get; set; }

        public required byte EstadoEntrega { get; set; }

        public required string NombreEstadoEntrega { get; set; }

        public long? UsuarioEntrega { get; set; }

        public string? NombreInstructorEntrega { get; set; }

        public DateTime? FechaEntrega { get; set; }

        public string? ComentariosReversionEntrega { get; set; }

        public required byte Estado { get; set; }

        public override string ToString()
        {
            return $"OrderDetailSummary {{ " +
                   $"Id: {Id}, " +
                   $"Nombre: {Nombre}, " +
                   $"Precio: {Precio}, " +
                   $"OrderId: {OrderId}, " +
                   $"EstadoEntrega: {EstadoEntrega}, " +
                   $"NombreEstadoEntrega: {NombreEstadoEntrega}, " +
                   $"UsuarioEntrega: {UsuarioEntrega}, " +
                   $"NombreInstructorEntrega: {NombreInstructorEntrega}, " +
                   $"FechaEntrega: {FechaEntrega:yyyy-MM-dd HH:mm:ss}, " +
                   $"ComentariosReversionEntrega: {ComentariosReversionEntrega}, " +
                   $"Estado: {Estado} " +
                   $"}}";
        }
    }
}
