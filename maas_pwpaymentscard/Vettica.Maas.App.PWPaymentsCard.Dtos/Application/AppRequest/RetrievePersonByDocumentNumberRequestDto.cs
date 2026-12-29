namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class RetrievePersonByDocumentNumberRequestDto
    {
        public string cognitoUserId { get; set; }
        public string nroDocumento { get; set; }
    }
}
