using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibTVRefCommonPortable.Utils
{
    public enum AppState
    {

    }
    public interface IStatePublisher
    {
        AppState CurrentState
        {
            get;
            set;
        }

        void SetState(AppState state);

    }
}
