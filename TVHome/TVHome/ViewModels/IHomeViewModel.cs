using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TVHome.ViewModels
{
    interface IHomeViewModel
    {
        void OnPropertyChanged(string name);
        void ChangeCurrentStatus(HomeStatus newStatus, bool isForceUpdate);
    }
}
