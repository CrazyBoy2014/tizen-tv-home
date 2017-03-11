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
using LibTVRefCommonPortable.Utils;

namespace LibTVRefCommmonPortable.Models
{
    public class AppShortcutController
    {
        public AppShortcutController()
        {

        }

        public async Task<IEnumerable<AppShortcutInfo>> GetInstalledApps()
        {
            DebuggingUtils.Dbg(">AppShortcutController, GetInstalledApps - start");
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

                var appShortcutInfo = new AppShortcutInfo()
                {
                    // TODO : Fill these correctly by using Tizen Device APIs
                    Installed = DateUtils.GetRandomDate(),
                    LastUsed = DateUtils.GetRandomDate(),
                };

                appShortcutInfo.StateDescriptions.Add("default", defaultStateDescription);
                appShortcutInfo.CurrentStateDescription = defaultStateDescription;
                appShortcutInfo.AppID = item.Key;
                appShortcutInfoList.Add(appShortcutInfo);
            }

            DebuggingUtils.Dbg("<AppShortcutController, GetInstalledApps - end");
            return appShortcutInfoList;
        }

        private void AddAllAppsAndMediaHubShortcut(ref List<AppShortcutInfo> returnPinnedAppsInfo)
        {
            var allAppsStateDescription = new StateDescription()
            {
                Label = "All apps",
                IconPath = "ic_tizen_home_list_allapps_normal.png",
                Action = new AppControlAction
                {
                    AppID = "org.tizen.example.TVApps.TizenTV",
                }
            };

            var allAppsShortcutInfo = new AppShortcutInfo();

            allAppsShortcutInfo.StateDescriptions.Add("default", allAppsStateDescription);
            allAppsShortcutInfo.CurrentStateDescription = allAppsStateDescription;

            returnPinnedAppsInfo.Insert(0, allAppsShortcutInfo);

            var mediaHubStateDescription = new StateDescription()
            {
                Label = "Media Hub",
                IconPath = "ic_tizen_home_list_mediahub_normal.png",
                Action = new AppControlAction
                {
                    AppID = "org.tizen.mediahub",
                }
            };

            var mediaHubShortcutInfo = new AppShortcutInfo();
            mediaHubShortcutInfo.StateDescriptions.Add("default", mediaHubStateDescription);
            mediaHubShortcutInfo.CurrentStateDescription = mediaHubStateDescription;

            returnPinnedAppsInfo.Insert(1, mediaHubShortcutInfo);
        }

        private void AppendAddPinShortcut(ref List<AppShortcutInfo> returnPinnedAppsInfo)
        {
            var addPinStateDescription = new StateDescription()
            {
                Label = "Add pin",
                IconPath = "ic_tizen_home_list_addpin_normal.png",
                Action = new AppControlAction
                {
                    AppID = "org.tizen.example.TVApps.TizenTV",
                }
            };

            var addPinShortcutInfo = new AppShortcutInfo();

            addPinShortcutInfo.StateDescriptions.Add("default", addPinStateDescription);
            addPinShortcutInfo.CurrentStateDescription = addPinStateDescription;

            returnPinnedAppsInfo.Add(addPinShortcutInfo);
        }

        private List<AppShortcutInfo> GetPinnedApps()
        {
            IApplicationManagerAPIs applicationManagerPort = DependencyService.Get<IApplicationManagerAPIs>();
            IEnumerable<AppShortcutInfo> pinned_apps_info = AppShortcutStorage.Read();
            string[] icons = { "ic_black.png", "ic_blue.png", "ic_green.png", "ic_red.png", "ic_yellow.png", "AppIcon.png" };

            List<AppShortcutInfo> returnPinnedAppsInfo = new List<AppShortcutInfo>();

            foreach (AppShortcutInfo appShortcutInfo in pinned_apps_info)
            {
                Dictionary<string, string> appInfo = applicationManagerPort.GetInstalledApplication(appShortcutInfo.AppID);

                if (appInfo == null)
                {
                    continue;
                }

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
                appShortcutInfo.IsPinned = true;
                returnPinnedAppsInfo.Add(appShortcutInfo);
            }

            return returnPinnedAppsInfo;
        }

        public IEnumerable<AppShortcutInfo> GetPinnedAppsWithDefaultShortcuts()
        {
            List<AppShortcutInfo> returnPinnedAppsInfo = GetPinnedApps();

            AddAllAppsAndMediaHubShortcut(ref returnPinnedAppsInfo);
            AppendAddPinShortcut(ref returnPinnedAppsInfo);

            return returnPinnedAppsInfo;
        }

        public Dictionary<string, string> GetPinnedAppsAppIDs()
        {
            IApplicationManagerAPIs applicationManagerPort = DependencyService.Get<IApplicationManagerAPIs>();
            IEnumerable<AppShortcutInfo> pinned_apps_info = AppShortcutStorage.Read();
            string[] icons = { "ic_black.png", "ic_blue.png", "ic_green.png", "ic_red.png", "ic_yellow.png", "AppIcon.png" };

            Dictionary<string, string> pinnedAppsDictionary = new Dictionary<string, string>();

            foreach (AppShortcutInfo appShortcutInfo in pinned_apps_info)
            {
                pinnedAppsDictionary.Add(appShortcutInfo.AppID, appShortcutInfo.AppID);
            }

            return pinnedAppsDictionary;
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
