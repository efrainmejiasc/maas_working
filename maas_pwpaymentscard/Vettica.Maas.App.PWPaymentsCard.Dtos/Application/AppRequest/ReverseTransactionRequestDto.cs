namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class ReverseTransactionRequestDto
    {
        public string cognitoUserId { get; set; }
        public string idTransaction { get; set; }
    }
}
