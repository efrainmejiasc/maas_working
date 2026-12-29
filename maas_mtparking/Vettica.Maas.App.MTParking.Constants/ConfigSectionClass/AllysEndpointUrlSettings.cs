using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Constants.ConfigSectionClass
{
    public class AllysEndpointUrlSettings
    {
        public string UrlBaseAccessPark { get; set; }
        public string UrlBaseIncomelec { get; set; }
        public string UrlBaseMitte { get; set; }
        public string SendNotificationPaymentAccessPark { get; set; }
        public string SendNotificationPaymentIncomelec { get; set; }
        public string SendNotificationPaymentMitte { get; set; }
        public string UrlAuthenticateIncomelec { get; set; }
        public string AccessPark_TokenAcces { get; set; }
        public string UsernameIncomelec{ get; set; }
        public string PasswordIncomelec { get; set; }
    }
}
