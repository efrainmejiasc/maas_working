namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoSyncNotApply:  CommonPropertyResponseDto
    {
        public Meta meta { get; set; }
        public int status { get; set; }
        public string title { get; set; }
        public List<ErrorNotApply> errors { get; set; }
    }

    public class ErrorNotApply
    {
        public string code { get; set; }
        public string detail { get; set; }
    }

    public class MetaNotApply
    {
        public string _messageId { get; set; }
        public DateTime _requestDateTime { get; set; }
        public string _applicationId { get; set; }
    }

}
