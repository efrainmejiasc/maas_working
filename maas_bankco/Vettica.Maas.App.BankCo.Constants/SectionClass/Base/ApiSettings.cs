using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Constants.SectionClass.Base
{
    public abstract class ApiSettings
    {
        [Required(AllowEmptyStrings = false)]
        public string Url { get; set; }

        public virtual string Name => GetType().Name.Replace("Settings", string.Empty);
    }
}
