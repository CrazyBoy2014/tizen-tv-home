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
using System;
using LibTVRefCommonPortable.Models;

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// A class to manage the Recent Shortcuts.
    /// </summary>
    public sealed class RecentShortcutStorage
    {
        /// <summary>
        /// A maximum number of recent apps and contents
        /// </summary>
        private static readonly int MaxRecents = 10;

        /// <summary>
        /// A method provides all Recent Shortcuts' information list.
        /// </summary>
        /// <returns>a Recent Shortcut information list.</returns>
        public static IEnumerable<RecentShortcutInfo> Read()
        {
            List<RecentShortcutInfo> recentShortcutInfoList = new List<RecentShortcutInfo>();
            IEnumerable<RecentApp> recentApps = null;

            try
            {
                recentApps = ApplicationManagerUtils.Instance.GetRecentApplications();
            }
            catch (Exception e)
            {
                DebuggingUtils.Err("GetRecentApplications failed. " + e.Message);
            }

            if (recentApps != null)
            {
                foreach (var item in recentApps)
                {
                    if (ManagedApps.IsHiddenRecentApp(item.AppID))
                    {
                        continue;
                    }

                    if (item.Applabel == null || item.Applabel.Length == 0 ||
                        item.LaunchedTime.CompareTo(new DateTime()) == 0 ||
                        item.Uri == null || item.Uri.Length == 0)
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

                        string capturedAppScreen = FileSystemUtils.Instance.PlatformShareStorage + item.AppID + ".jpg";
                        if (FileSystemUtils.Instance.IsFileExist(capturedAppScreen))
                        {
                            recentShortcutInfo.ScreenshotPath = capturedAppScreen;
                        }
                        else
                        {
                            string testScreenShot = FileSystemUtils.Instance.AppResourceStorage + item.AppID + ".png";
                            if (FileSystemUtils.Instance.IsFileExist(testScreenShot))
                            {
                                recentShortcutInfo.ScreenshotPath = testScreenShot;
                            }
                        }
                    }
                    else
                    {
                        recentShortcutInfo.ScreenshotPath = item.ScreenShot;
                    }

                    recentShortcutInfo.Type = RecentShortcutType.Application;
                    recentShortcutInfo.StateDescriptions.Add("default", defaultStateDescription);
                    recentShortcutInfo.CurrentStateDescription = defaultStateDescription;
                    recentShortcutInfo.Id = item.AppID;
                    recentShortcutInfo.Date = item.LaunchedTime;
                    recentShortcutInfoList.Add(recentShortcutInfo);
                }
            }

            IEnumerable<RecentlyPlayedMedia> recentMedias = MediaContentUtils.Instance.GetRecentlyPlayedMedia(MaxRecents);
            foreach (var item in recentMedias)
            {
                if (item.FilePath == null || item.FilePath.Length == 0)
                {
                    continue;
                }

                // DebuggingUtils.Dbg("media :" + item.DisplayName + ", PlayedAt : " + item.PlayedAt.ToString());
                var defaultStateDescription = new StateDescription()
                {
                    Label = item.DisplayName,
                    IconPath = "ic_launcher_mediahub_138.png",
                    Action = new MediaControlAction()
                    {
                        AppID = "org.tizen.xamediahub",
                        FileUri = "file://" + item.FilePath,
                    }
                };
                var mediaControlAction = defaultStateDescription.Action as MediaControlAction;

                mediaControlAction.ExtraData.Add("View By", "All");
                mediaControlAction.ExtraData.Add("Media type", "Video");
                mediaControlAction.ExtraData.Add("Media Id", item.MediaId);

                var recentShortcutInfo = new RecentShortcutInfo();

                recentShortcutInfo.ScreenshotPath = item.FilePath + ".tn";

                if (item.ThumbnailPath != null)
                {
                    if (FileSystemUtils.Instance.IsFileExist(item.ThumbnailPath))
                    {
                        recentShortcutInfo.ScreenshotPath = item.ThumbnailPath;
                    }
                }

                recentShortcutInfo.Type = RecentShortcutType.Media;
                recentShortcutInfo.StateDescriptions.Add("default", defaultStateDescription);
                recentShortcutInfo.CurrentStateDescription = defaultStateDescription;
                recentShortcutInfo.Id = "org.tizen.xamediahub";
                recentShortcutInfo.Date = item.PlayedAt.ToUniversalTime();
                recentShortcutInfoList.Add(recentShortcutInfo);
            }

            recentShortcutInfoList.Sort();
            if (recentShortcutInfoList.Count > MaxRecents)
            {
                recentShortcutInfoList.RemoveRange(MaxRecents, recentShortcutInfoList.Count - MaxRecents);
            }

            return recentShortcutInfoList;
        }

        /// <summary>
        /// A method deletes a Recent Shortcut.
        /// </summary>
        /// <param name="appId">An application ID</param>
        public static void Delete(string appId)
        {
            ApplicationManagerUtils.Instance.DeleteRecentApplication(appId);
        }

        /// <summary>
        /// A method deletes all Recent Shortcuts.
        /// </summary>
        public static void DeleteAll()
        {
            ApplicationManagerUtils.Instance.DeleteAllRecentApplication();
        }
    }
}
