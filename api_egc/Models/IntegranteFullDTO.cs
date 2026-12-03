namespace api_egc.Models
{
    public class IntegranteFullDTO
    {
        public required long IdIntegrante { get; set; }

        public required string Nombres { get; set; }

        public required string Apellidos { get; set; }

        public required int Edad { get; set; }

        public required string Telefono { get; set; }

        public required long IdEstablecimiento { get; set; }

        public required string NombreEstablecimiento { get; set; }

        public string? OtroEstablecimientoNombre { get; set; }

        public required long IdCarrera { get; set; }

        public required string NombreCarrera { get; set; }

        public string? OtroCarreraNombre { get; set; }

        public required long IdGrado { get; set; }

        public required string NombreGrado { get; set; }

        public string? OtroGradoNombre { get; set; }

        public required string Seccion { get; set; }

        public required long IdEscuadra { get; set; }

        public required string NombreEscuadra { get; set; }

        /// <summary>
        /// 0 - No || 1 - SI
        /// </summary>
        public required byte EsNuevo { get; set; }

        public required string NombreEncargado { get; set; }

        public required string TelefonoEncargado { get; set; }

        public required long IdPuesto { get; set; }

        public required string NombrePuesto { get; set; }

        public string? Usuario { get; set; }

        /// <summary>
        /// 1 - Si | 2 - No
        /// </summary>
        public required byte ComplicacionMedica { get; set; }

        public string? DescripcionComplicacionMedica { get; set; }

        public required byte PerteneceALinea { get; set; }

        /// <summary>
        /// 1 - A | 2 - B | 3 - Fabrica
        /// </summary>
        public required byte IdCategoria { get; set; }

        public required string NombreCategoria { get; set; }

    }
}
