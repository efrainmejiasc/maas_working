using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.Utilities;

namespace Vettica.Maas.App.PsePayments.Core.Constants
{
    public class Variable
    {
        public static string URL_MICRO_CARD { get { return (HelperConfiguration.GetParam("URL_MICRO_CARD") ?? ""); } }
        public static string PATH_CASHINCARD { get { return (HelperConfiguration.GetParam("PATH_CASHINCARD") ?? ""); } }
        public static string URL_CASHINCARD { get { return $"{URL_MICRO_CARD}/{PATH_CASHINCARD}"; } }

        public static string URL_MICRO_DATA { get { return (HelperConfiguration.GetParam("URL_MICRO_DATA") ?? ""); } }
        public static string PATH_UPDATESTATUSRECHARGE { get { return (HelperConfiguration.GetParam("PATH_UPDATESTATUSRECHARGE") ?? ""); } }
        public static string URL_UPDATESTATUSRECHARGE { get { return $"{URL_MICRO_DATA}/{PATH_UPDATESTATUSRECHARGE}"; } }
        public static int LIST_QUEBE_PROCESS { get { return int.Parse(HelperConfiguration.GetParam("LIST_QUEBE_PROCESS") ?? ""); } }
        public static string URL_BASE_PW { get { return (HelperConfiguration.GetParamUrlPw("UrlBase") ?? ""); } }
        public static string ORIGENMS_IDPAGO { get { return HelperConfiguration.GetParam("ORIGENMS_IDPAGO"); } }
    }
}