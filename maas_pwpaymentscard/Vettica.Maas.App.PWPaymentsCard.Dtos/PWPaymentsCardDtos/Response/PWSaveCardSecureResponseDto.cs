namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response
{
    public class PWSaveCardSecureResponseDto : CommonPropertyResponseDto
    {
        public SaveCardSecureResponse data { get; set; }
    }
    public class SaveCardSecureResponse
    {
        public int status { get; set; }
        public string message { get; set; }
        public ItemSaveCardSecureResponse item { get; set; }
        public object errors { get; set; }
    }

    public class ItemSaveCardSecureResponse
    {
        public string bin { get; set; }
        public string customerId { get; set; }
        public string typeObject { get; set; }
        public string uuidPl { get; set; }
        public string typePl { get; set; }
        public string token { get; set; }
        public string brand { get; set; }
        public string country { get; set; }
        public string holder { get; set; }
        public string last4 { get; set; }
        public bool isSaved { get; set; }
        public string additional { get; set; }
        public string bank { get; set; }
        public bool? prepaid { get; set; }
        public object validationDate { get; set; }
        public DateTime creationDate { get; set; }
        public string brandDescription { get; set; }
        public bool autorizacion1581 { get; set; }
        public string id { get; set; }
        public bool status { get; set; }
    }
}
