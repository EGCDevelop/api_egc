using System.Text.Json.Serialization;

namespace api_egc.Models.Uniforms.DTO
{
    public class UpdateDeliveryDTO
    {
        [JsonPropertyName("orderDetail")]
        public required OrderDetailSummary OrderDetail { get; set; }

        [JsonPropertyName("uniformOrder")]
        public required UniformOrder UniformOrder { get; set; }
    }
}
