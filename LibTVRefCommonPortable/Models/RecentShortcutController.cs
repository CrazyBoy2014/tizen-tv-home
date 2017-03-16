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
using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Utils;

using Xamarin.Forms;

namespace LibTVRefCommonPortable.Models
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

        public async Task<IEnumerable<RecentShortcutInfo>> GetList()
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
                // TODO : Revert this after getting a API from app framework team.
                //recentShortcutInfo.ScreenshotPath = "screenshot_" + item.Value[0] + ".png";
                recentShortcutInfo.ScreenshotPath = "screenshot.png";
                recentShortcutInfo.StateDescriptions.Add("default", defaultStateDescription);
                recentShortcutInfo.CurrentStateDescription = defaultStateDescription;
                recentShortcutInfoList.Add(recentShortcutInfo);
            }

            return recentShortcutInfoList;

        }
    }
}
