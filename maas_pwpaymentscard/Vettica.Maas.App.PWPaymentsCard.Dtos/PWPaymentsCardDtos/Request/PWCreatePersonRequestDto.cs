namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request
{
    public class PWCreatePersonRequestDto
    {
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string ididentificationtype { get; set; }
        public string identification { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string address { get; set; }
        public string zipcode { get; set; }
    }
}
