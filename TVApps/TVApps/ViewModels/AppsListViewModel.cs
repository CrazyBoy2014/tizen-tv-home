/*
 * Copyright (c) 2017 Samsung Electronics Co., Ltd
 *
 * Licensed under the Flora License, Version 1.1 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://floralicense.org/license/
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TVApps.Models;
using TVApps.Utils;
using Xamarin.Forms;

namespace TVApps.ViewModels
{
    class AppsListViewModel
    {
        public ObservableCollection<AppItem> AppItems { get; set; }

        public AppsListViewModel()
        {
            AppItems = new ObservableCollection<AppItem>();

            GetInstalledApps();
        }

        private async void GetInstalledApps()
        {
            IApplicationManagerAPIs applicationManagerPort = DependencyService.Get<IApplicationManagerAPIs>();

            IEnumerable<AppItem> appList = await applicationManagerPort.GetAllInstalledApplication();
            foreach (var item in appList)
            {
                AppItems.Add(item);
                DebuggingUtils.Dbg("ADD " + item.Title + ", " + item.IconUrl);
            }
        }

        public void AddItem()
        {
            AppItems.Add(new AppItem());
        }

        public void RemoveItem()
        {
            if (AppItems.Count > 0)
            {
                AppItems.RemoveAt(0);
            }
        }

        public void SortItem()
        {
            AppItems = new ObservableCollection<AppItem>(AppItems.OrderByDescending(AppItem => AppItem.Title));
        }
    }
}
