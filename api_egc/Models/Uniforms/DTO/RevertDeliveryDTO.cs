using System.Text.Json.Serialization;

namespace api_egc.Models.Uniforms.DTO
{
    public class RevertDeliveryDTO
    {
        [JsonPropertyName("orderDetail")]
        public required OrderDetailSummary OrderDetail { get; set; }

        [JsonPropertyName("uniformOrder")]
        public required UniformOrder UniformOrder { get; set; }

        [JsonPropertyName("userId")]
        public required long UserId { get; set; }

        [JsonPropertyName("userName")]
        public required string UserName { get; set; }
    }
}
