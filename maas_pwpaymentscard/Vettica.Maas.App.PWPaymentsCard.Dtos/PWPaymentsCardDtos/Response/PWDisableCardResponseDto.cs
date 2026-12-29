namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response
{
    public class PWDisableCardResponseDto : CommonPropertyResponseDto
    {
        public DisableCardResponseDto data { get; set; }
    }

    public class DisableCardResponseDto
    {
        public bool success { get; set; }
        public string message { get; set; }
    }
}
