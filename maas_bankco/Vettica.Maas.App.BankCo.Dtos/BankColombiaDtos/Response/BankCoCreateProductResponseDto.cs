

using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoCreateProductResponseDto : CommonPropertyResponseDto
    {
        public DataCreateProductResponse data { get; set; }
        public MetaCreateProductResponse meta { get; set; }

    }

    public class CustomerCreateProductResponse
    {
        public IdentificationCreateProductResponse Identification { get; set; }
    }

    public class DataCreateProductResponse
    {
        public ProductDetailsCreateProductResponse productDetails { get; set; }
        public CustomerCreateProductResponse customer { get; set; }
        public string confirmId { get; set; }
    }

    public class IdentificationCreateProductResponse
    {
        public string RelationshipId { get; set; }
    }

    public class MetaCreateProductResponse
    {
        public DateTime _requestDateTime { get; set; }
        public string _applicationId { get; set; }
        public string _messageId { get; set; }
    }

    public class ProductDetailsCreateProductResponse
    {
        public string masked { get; set; }
        public string type { get; set; }
    }

}
