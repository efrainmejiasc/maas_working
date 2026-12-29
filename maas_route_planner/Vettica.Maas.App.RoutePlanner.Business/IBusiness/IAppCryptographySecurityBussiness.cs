using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Business.IBusiness
{
    public interface IAppCryptographySecurityBussiness
    {
        string Encrypted(string strToEncrypted);
        string Decrypted(string strEncrypted);
    }
}
