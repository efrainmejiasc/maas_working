namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request
{
    public class PWSaveCardSecureRequestDto
    {
        public string additional { get; set; }
        public string card_cvv { get; set; }
        public string card_expiry_month { get; set; }
        public string card_expiry_year { get; set; }
        public string card_holder { get; set; }
        public string card_pan { get; set; }
        public string customer_ext_id { get; set; }
        public string idsubscripcion { get; set; }
        public string idterminal { get; set; }
        public string idtransaction { get; set; }
        public bool validate { get; set; }
    }
}
