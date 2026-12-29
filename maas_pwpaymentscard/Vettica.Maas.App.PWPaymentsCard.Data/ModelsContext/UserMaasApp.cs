namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

public partial class UserMaasApp
{
    public long PkUserId { get; set; }

    public string PhoneNumber { get; set; }

    public string FirstName { get; set; }

    public string SecondName { get; set; }

    public string FirstLastName { get; set; }

    public string SecondLastName { get; set; }

    public string Email { get; set; }

    public string? FirmwareMobile { get; set; }

    public DateTime? AuthenticateDate { get; set; }

    public DateTime CreateDate { get; set; }

    public bool IsEnable { get; set; }

    public bool IsAuthenticate { get; set; }

    public long? IdentificationTypeId { get; set; }

    public string Identification { get; set; }

    public DateOnly? DateExpedition { get; set; }

    public long? ExpeditionPlaceId { get; set; }

    public string OperationId { get; set; }

    public string SesionId { get; set; }

    public short? TypeOtp { get; set; }

    public DateTime? OtpAuthenticationDate { get; set; }

    public string PinId { get; set; }

    public bool LinkedWallet { get; set; }

    public short NumberWalletDiferentInformation { get; set; }

    public bool? TutorialViewed { get; set; }

    public string Provider { get; set; }

    public string IdAdvertising { get; set; }

    public DateTime? DateTermsConditions { get; set; }

    public long? TermsConditionsId { get; set; }

    public int? OtpsGenerated { get; set; }

    public DateTime? DateOtpsGenerated { get; set; }

    public long? QuerysTullave { get; set; }

    public long? QuerysCityMapper { get; set; }

    public int? Recharges { get; set; }

    /// <summary>
    /// Id del usuario de cognito (uuid sub del tokenId de cognito)
    /// </summary>
    public Guid? CognitoUserId { get; set; }

    public string Address { get; set; }

    public bool ValidateIdentity { get; set; }

    public DateTime? BirthDate { get; set; }

    public string HashUser { get; set; }
    public DateTime? ValidateIdentityDate { get; set; }
    public string ValidateIdentityEmail { get; set; }
}
