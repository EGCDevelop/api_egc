namespace api_egc.Models.CashClosing.DTOs
{
    public class CashRegisterSummary
    {
        public required DateOnly FechaCaja { get; set; }

        public required int TotalUsuarios { get; set; }

        public required int CantidadPagos { get; set; }

        public required decimal TotalRecaudado { get; set; }

        /// <summary>
        /// 1 - Pendiente | 2 - Cerrado | 3 - Cancelado
        /// </summary>
        public required byte Estado { get; set; }

        public required int TotalCajasCerradas { get; set; }

        public required int TotalCajasPendientes { get; set; }
    }
}
