using System.Text.Json.Serialization;

namespace api_egc.Models.CashClosing.DTOs
{
    public class SaveCashRegisterClosingDTO
    {
        [JsonPropertyName("billetes")]
        public required List<Billetes> Billetes { get; set; }

        [JsonPropertyName("cierreCajaId")]
        public required long CierreCajaId { get; set; }

        [JsonPropertyName("comentario")]
        public string? Comentario { get; set; }

        [JsonPropertyName("userCloseCashRegister")]
        public required long UserCloseCashRegister { get; set; }

    }
}
