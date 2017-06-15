using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibTVRefCommonPortable.Utils
{
    public interface IStateSubscriber
    {
        void OnStateChanged(AppState state);
    }
}
