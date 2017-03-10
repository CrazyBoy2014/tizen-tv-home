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
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using LibTVRefCommmonPortable.DataModels;
using LibTVRefCommmonPortable.Utils;

using Xamarin.Forms;

namespace LibTVRefCommmonPortable.Models
{
    public class RecentShortcutController
    {
        public RecentShortcutController()
        {
        }

        public void Remove(RecentShortcutInfo history)
        {
            RecentShortcutStorage.Delete(history);
        }

        public void RemoveAll()
        {
            RecentShortcutStorage.DeleteAll();
        }

        public bool Update(RecentShortcutInfo shortcut)
        {
            RecentShortcutStorage.Update(shortcut);
            return false;
        }

        public IEnumerable<RecentShortcutInfo> GetList()
        {
            // TODO : This is a clone of AppShorcutController.ReadFromFile(). Write new code by using RUA
            IEnumerable<AppShortcutInfo> pinned_apps_info = AppShortcutStorage.Read();
            IApplicationManagerAPIs applicationManagerPort = DependencyService.Get<IApplicationManagerAPIs>();
            List<RecentShortcutInfo> recentShortcutInfoList = new List<RecentShortcutInfo>();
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
                    var newRecentShortcutInfo = new RecentShortcutInfo();
                    newRecentShortcutInfo.ScreenshotPath = "screenshot.png";
                    // newRecentShortcutInfo.ScreenshotPath = "screenshot_" + appShortcutInfo.AppID + ".png";
                    newRecentShortcutInfo.StateDescriptions.Add("default", defaultStateDescription);
                    newRecentShortcutInfo.CurrentStateDescription = defaultStateDescription;
                    recentShortcutInfoList.Add(newRecentShortcutInfo);
                }
            }

            return recentShortcutInfoList;
        }

        public async Task<IEnumerable<RecentShortcutInfo>> GetListAsync()
        {
            IApplicationManagerAPIs applicationManagerPort = DependencyService.Get<IApplicationManagerAPIs>();
            List<RecentShortcutInfo> recentShortcutInfoList = new List<RecentShortcutInfo>();

            var applicationList = await applicationManagerPort.GetRecentApplications();
            foreach (KeyValuePair<string, string[]> item in applicationList)
            {
                var defaultStateDescription = new StateDescription()
                {
                    Label = item.Value[0],
                    IconPath = item.Value[2],
                    Action = new AppControlAction()
                    {
                        AppID = item.Key
                    }
                };
                var recentShortcutInfo = new RecentShortcutInfo();
                recentShortcutInfo.ScreenshotPath = "screenshot_" + item.Value[0] + ".png";
                recentShortcutInfo.StateDescriptions.Add("default", defaultStateDescription);
                recentShortcutInfo.CurrentStateDescription = defaultStateDescription;
                recentShortcutInfoList.Add(recentShortcutInfo);
            }

            return recentShortcutInfoList;

        }
    }
}
