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
using Xamarin.Forms;

using LibTVRefCommmonPortable.DataModels;
using LibTVRefCommmonPortable.Utils;
using System.Threading.Tasks;

namespace LibTVRefCommmonPortable.Models
{
    public class AppShortcutController
    {

        public AppShortcutController()
        {

        }

        public async Task<IEnumerable<AppShortcutInfo>> GetInstalledApps()
        {
            IApplicationManagerAPIs applicationManagerPort = DependencyService.Get<IApplicationManagerAPIs>();
            List<AppShortcutInfo> appShortcutInfoList = new List<AppShortcutInfo>();

            var installedAppList = await applicationManagerPort.GetAllInstalledApplication();

            foreach (KeyValuePair<string, string[]> item in installedAppList)
            {
                var defaultStateDescription = new StateDescription()
                {
                    Label = item.Value[0],
                    IconPath = item.Value[2],
                    Action = new AppControlAction()
                    {
                        AppID = item.Key,
                    }
                };
                var appShortcutInfo = new AppShortcutInfo();

                appShortcutInfo.StateDescriptions.Add("default", defaultStateDescription);
                appShortcutInfo.CurrentStateDescription = defaultStateDescription;
                appShortcutInfoList.Add(appShortcutInfo);
            }

            return appShortcutInfoList;
        }

        public IEnumerable<AppShortcutInfo> GetPinnedApps()
        {
            IApplicationManagerAPIs applicationManagerPort = DependencyService.Get<IApplicationManagerAPIs>();
            IEnumerable<AppShortcutInfo> pinned_apps_info = AppShortcutStorage.Read();
            string[] icons = { "ic_black.png", "ic_blue.png", "ic_green.png", "ic_red.png", "ic_yellow.png", "AppIcon.png" };

            foreach (AppShortcutInfo appShortcutInfo in pinned_apps_info)
            {
                Dictionary<string, string> appInfo = applicationManagerPort.GetInstalledApplication(appShortcutInfo.AppID);

                if (appInfo != null)
                {
                    string appLabel;
                    string appIconPath;

                    appInfo.TryGetValue("Label", out appLabel);
                    appInfo.TryGetValue("IconPath", out appIconPath);

                    DebuggingUtils.Dbg("AppID: " + appShortcutInfo.AppID + ", Label : " + appLabel + " IconPath : " + appIconPath);
                    Random random = new Random();
                    var defaultStateDescription = new StateDescription()
                    {
                        Label = appLabel,
                        IconPath = appIconPath ?? icons[random.Next(0, 6)],
                        Action = new AppControlAction
                        {
                            AppID = appShortcutInfo.AppID,
                        }
                    };

                    appShortcutInfo.StateDescriptions.Add("default", defaultStateDescription);
                    appShortcutInfo.CurrentStateDescription = defaultStateDescription;
                }
                else
                {
                    // TODO : Remove the broken appInfo from pinned_apps_info
                }
            }

            return pinned_apps_info;
        }

        public void UpdatePinnedApps(IEnumerable<AppShortcutInfo> pinnedAppsInfo)
        {
            AppShortcutStorage.Write(pinnedAppsInfo);
        }

        private bool AddAppShortcutChangedListener()
        {
            // TODO : register to Tizen app framework to get notification of app list change.
            return false;
        }

        public void AddFileSystemChangedListener(EventHandler<EventArgs> eventListener)
        {
            if (AppShortcutStorage.Instance != null)
            {
                AppShortcutStorage.Instance.AddFileSystemChangedListener(eventListener);
            }
            else
            {
                DebuggingUtils.Dbg("AppShortcutStorage Instance is NULL");
            }
        }
    }
}
