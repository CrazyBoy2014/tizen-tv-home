using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TVHome.Utils
{
    public interface IAppControl
    {
        void SendLaunchRequest(string PkgID);
    }
}
