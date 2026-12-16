using api_egc.Models.Uniforms;

namespace api_egc.Models.CashClosing
{
    public class CashRegisterClosingDetail
    {
        public required long Id { get; set; }

        public required long ClosingId { get; set; }

        public required int NumberOneBills { get; set; }

        public required int NumberFiveBills { get; set; }

        public required int NumberTenBills { get; set; }

        public required int NumberTwentyBills { get; set; }

        public required int NumberFiftyBills { get; set; }

        public required int NumberOneHundredBills { get; set; }

        public required int TwoHundredBills { get; set; }

        public override string ToString()
        {
            return $"{{{nameof(Id)}={Id.ToString()}, {nameof(ClosingId)}={ClosingId.ToString()}, {nameof(NumberOneBills)}={NumberOneBills.ToString()}, {nameof(NumberFiveBills)}={NumberFiveBills.ToString()}, {nameof(NumberTenBills)}={NumberTenBills.ToString()}, {nameof(NumberTwentyBills)}={NumberTwentyBills.ToString()}, {nameof(NumberFiftyBills)}={NumberFiftyBills.ToString()}, {nameof(NumberOneHundredBills)}={NumberOneHundredBills.ToString()}, {nameof(TwoHundredBills)}={TwoHundredBills.ToString()}}}";
        }
    }
}
