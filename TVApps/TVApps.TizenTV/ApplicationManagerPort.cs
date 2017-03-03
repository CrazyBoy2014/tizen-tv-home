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

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xamarin.Forms.Platform.Tizen.Native;
using Tizen;
using Tizen.Applications;
using TVApps.Utils;
using TVApps.Models;

namespace TVApps.TizenTV.Ports
{
    class ApplicationManagerPort : IApplicationManagerAPIs
    {
        public async Task<IEnumerable<AppItem>> GetAllInstalledApplication()
        {
            try
            {
                List<AppItem> appItemList = new List<AppItem>();
                Task<IEnumerable<ApplicationInfo>> task = ApplicationManager.GetInstalledApplicationsAsync();
                if (task == null)
                {
                    DebuggingPort.D("GetInstalledApplication failed");
                    return null;
                }

                IEnumerable<ApplicationInfo> installedList = await task;

                foreach (var appInfo in installedList)
                {
                    DebuggingPort.D("-------------------------------------");
                    DebuggingPort.D("TRY" + appInfo.ToString());
                    if (appInfo.IsNoDisplay)
                    {
                        continue;
                    }

                    Package pkgInfo = PackageManager.GetPackage(appInfo.PackageId);
                    if (pkgInfo == null)
                    {
                        continue;
                    }

                    DebuggingPort.D("TRY" + pkgInfo.ToString());

                    if (pkgInfo.IsSystemPackage)
                    {
                        continue;
                    }

                    DebuggingPort.D("ADD" + appInfo.ToString());
                    AppItem item = new AppItem();
                    item.Title = appInfo.Label;
                    item.IconUrl = appInfo.IconPath;
                    item.IconColor = "#00000000";
                    appItemList.Add(item);
                }

                return appItemList;
            }
            catch (Exception exception)
            {
                DebuggingPort.E(exception.Message);
                return null;
            }
        }

    }
}