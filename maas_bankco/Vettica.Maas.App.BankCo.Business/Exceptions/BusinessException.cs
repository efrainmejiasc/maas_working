namespace Vettica.Maas.App.BankCo.Business.Exceptions
{
    /// <summary>
    /// Main class for Business Exception builders
    /// </summary>
    public class BusinessException : ArgumentException
    {
        public BusinessException(string message, int code, SystemException innerException)
            : base(message, innerException)
        {
            Code = code;
        }
        public BusinessException(string message, int code = 0)
            : base(message)
        {
            Code = code;
        }

        public int Code { get; set; }
    }
}
