using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class RemoveCardClientRequestDto
    {
        [Required]
        public string cognitoUserId { get; set; }
        [Required]
        public string cardLastFourNumber { get; set; }
    }
}
