using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.Entities
{
    public class UserMaasApp
    {
        [Key]
        public long PK_UserId { get; set; }
        [StringLength(64)]
        //[Unicode(false)]
        public string? PhoneNumber { get; set; }
        [StringLength(50)]
        public string? FirstName { get; set; }
        [StringLength(50)]
        public string? SecondName { get; set; }
        [StringLength(50)]
        public string? FirstLastName { get; set; }
        [StringLength(50)]
        public string? SecondLastName { get; set; }
        [StringLength(100)]
        public string? Email { get; set; }
        //[Unicode(false)]
        public string? FirmwareMobile { get; set; }
        public bool IsAuthenticate { get; set; } = false;
        public bool LinkedWallet { get; set; } = false;
        public int NumberWalletDiferentInformation { get; set; } = 0;
        public Guid? CognitoUserId { get; set; }
        public DateTime? AuthenticateDate { get; set; }
        public DateTime? CreateDate { get; set; }
        public bool IsEnable { get; set; }
        public string? Identification { get; set; }
        [Column(TypeName = "date")]
        public DateTime? DateExpedition { get; set; }
        public bool? TutorialViewed { get; set; } = false; //Validar
        public string? Provider { get; set; }
        public bool ValidateIdentity { get; set; }

        public DateTime? BirthDate { get; set; }

        [StringLength(1)]
        public string? Gender { get; set; }
        [StringLength(100)]
        public string? Address { get; set; }

        public string? IdAdvertising { get; set; }
        public long? TermsConditionsId { get; set; }
        public long? QuerysTullave { get; set; }
        public long? QuerysCityMapper { get; set; }
        public int? OTPsGenerated { get; set; }
        public DateTime? DateOTPsGenerated { get; set; }
        public long? Recharges { get; set; }

        public string? HashUser { get; set; } = null!;

        public DateTime? ValidateIdentityDate { get; set; }
        public string? ValidateIdentityEmail { get; set; }


        [NotMapped]
        public bool UpdateFieldsValidateIdentity { get; set; }
    }
}
