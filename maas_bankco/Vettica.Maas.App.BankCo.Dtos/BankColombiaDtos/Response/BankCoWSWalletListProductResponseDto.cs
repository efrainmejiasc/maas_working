namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoWSWalletListProductResponseDto: CommonPropertyResponseDto
    {
        public DataWSWalletListProductResponse data { get; set; }
    }

    public class AccountWSWalletListProductResponse
    {
        public string type { get; set; }
        public string numberMasked { get; set; }
        public string numberEncoded { get; set; }
    }

    public class DataWSWalletListProductResponse
    {
        public List<AccountWSWalletListProductResponse> accounts { get; set; }
    }
}
