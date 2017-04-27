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

using System.Collections.Generic;
using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Utils;

using Xamarin.Forms;

namespace LibTVRefCommonPortable.Models
{
    /// <summary>
    /// A class provides Recent Shortcut information to the ViewModel
    /// The Recent Shortcut can be a app which is recently used and
    /// a content which is recently consumed in the TV.
    /// </summary>
    public class RecentShortcutController
    {
        /// <summary>
        /// A constructor
        /// </summary>
        public RecentShortcutController()
        {
        }

        /// <summary>
        /// A method removes a Recent Shortcut.
        /// </summary>
        /// <param name="appId">a Recent Shortcut's appId to be removed.</param>
        public void Remove(string appId)
        {
            //RecentShortcutStorage.Delete(history);
            RecentShortcutStorage.Delete(appId);
        }

        /// <summary>
        /// A method removes all Recent Shortcuts.
        /// </summary>
        public void RemoveAll()
        {
            RecentShortcutStorage.DeleteAll();
        }

        /// <summary>
        /// A method updates Recent Shortcut.
        /// </summary>
        /// <param name="shortcut">A Recent Shortcut to be updated.</param>
        /// <returns>A Status of Update</returns>
        public bool Update(RecentShortcutInfo shortcut)
        {
            return RecentShortcutStorage.Update(shortcut);
        }

        /// <summary>
        /// A method provides a Recent Shortcut list.
        /// </summary>
        /// <returns>A Recent Shortcut list.</returns>
        public IEnumerable<RecentShortcutInfo> GetList()
        {
            List<RecentShortcutInfo> recentShortcutInfoList = new List<RecentShortcutInfo>();

            var defaultStateDescription = new StateDescription()
            {
                Label = "Youtube",
                IconPath = "ic_home_settings_all_138.png",
                Action = new AppControlAction()
                {
                    AppID = "org.tizen.example.Youtube.TizenTV",
                }
            };
            var recentShortcutInfo = new RecentShortcutInfo();
            string testScreenShot = "org.tizen.example.Youtube.Tizen.png";

            recentShortcutInfo.ScreenshotPath = testScreenShot;

            recentShortcutInfo.StateDescriptions.Add("default", defaultStateDescription);
            recentShortcutInfo.CurrentStateDescription = defaultStateDescription;
            recentShortcutInfo.AppID = "org.tizen.example.Youtube.TizenTV";
            recentShortcutInfoList.Add(recentShortcutInfo);

            /*var recentApps = ApplicationManagerUtils.GetRecentApplications();
            foreach (var item in recentApps)
            {
                if (ManagedApps.IsHiddenRecentApp(item.AppID))
                {
                    continue;
                }

                var defaultStateDescription = new StateDescription()
                {
                    Label = item.Applabel,
                    IconPath = item.IconPath,
                    Action = new AppControlAction()
                    {
                        AppID = item.AppID,
                    }
                };
                var recentShortcutInfo = new RecentShortcutInfo();

                if (item.ScreenShot == null)
                {
                    recentShortcutInfo.ScreenshotPath = "screenshot.png";

                    IFileSystemAPIs fsApi = DependencyService.Get<IFileSystemAPIs>();
                    if (fsApi != null)
                    {
                        // Temporary, use preinstalled screenshot
                        string capturedAppScreen = @"/tmp/" + item.AppID + ".jpg";
                        if (fsApi.IsFileExist(capturedAppScreen))
                        {
                            recentShortcutInfo.ScreenshotPath = capturedAppScreen;
                        }
                        else
                        {
                            //string testScreenShot = fsApi.PlatformShareStorage + item.AppID + ".png";
                            string testScreenShot = fsApi.AppResourceStorage + item.AppID + ".png";
                            if (fsApi.IsFileExist(testScreenShot))
                            {
                                recentShortcutInfo.ScreenshotPath = testScreenShot;
                            }
                        }
                    }
                }
                else
                {
                    recentShortcutInfo.ScreenshotPath = item.ScreenShot;
                }

                recentShortcutInfo.StateDescriptions.Add("default", defaultStateDescription);
                recentShortcutInfo.CurrentStateDescription = defaultStateDescription;
                recentShortcutInfo.AppID = item.AppID;
                recentShortcutInfoList.Add(recentShortcutInfo);
            }*/

            return recentShortcutInfoList;

        }
    }
}
