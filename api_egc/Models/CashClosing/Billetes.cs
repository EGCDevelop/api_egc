namespace api_egc.Models.CashClosing
{
    public class Billetes
    {
        public required int Denominacion { get; set; }

        public required int Cantidad { get; set; }

        public override string ToString()
        {
            return $"Denominación: {Denominacion}, Cantidad: {Cantidad}";
        }
    }
}
