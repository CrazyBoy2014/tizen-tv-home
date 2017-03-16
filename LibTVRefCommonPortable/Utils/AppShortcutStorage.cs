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
using System.Xml.Serialization;
using System.IO;

using LibTVRefCommonPortable.DataModels;

using Xamarin.Forms;
using System.Threading.Tasks;
using System.Diagnostics;

namespace LibTVRefCommonPortable.Utils
{
    public class AppShortcutStorage
    {
        // TODO : Make this working proeprly, a accessing below directory is not permitted.
        // private String storagePath = "/home/owner/apps_rw/TVHome.TizenTV/res/pinned_apps_info.xml";
        private static String storagePath = "/opt/usr/home/owner/share/pinned_apps_info.xml";

        private static IFileSystemWatcherAPIs fileSystemWatcher = DependencyService.Get<IFileSystemWatcherAPIs>();
        private static AppShortcutStorage instance = new AppShortcutStorage();

        public static AppShortcutStorage Instance
        {
            get { return instance; }
        }

        private AppShortcutStorage()
        {
            fileSystemWatcher.Run();
        }

        private static List<AppShortcutInfo> GetSampleList()
        {
            var pinnedAppsInfo = new List<AppShortcutInfo>();

            pinnedAppsInfo.Add(new AppShortcutInfo()
            {
                AppID = "org.tizen.settings",
            });

            pinnedAppsInfo.Add(new AppShortcutInfo()
            {
                AppID = "org.tizen.chromium-efl.ubrowser",
            });

            pinnedAppsInfo.Add(new AppShortcutInfo()
            {
                AppID = "org.tizen.dpm-toolkit",
            });

            pinnedAppsInfo.Add(new AppShortcutInfo()
            {
                AppID = "org.tizen.infosquare",
            });

            pinnedAppsInfo.Add(new AppShortcutInfo()
            {
                AppID = "org.tizen.mediahub",
            });

            pinnedAppsInfo.Add(new AppShortcutInfo()
            {
                AppID = "org.tizen.heremaps-uc",
            });

            pinnedAppsInfo.Add(new AppShortcutInfo()
            {
                AppID = "org.tizen.ode",
            });

            pinnedAppsInfo.Add(new AppShortcutInfo()
            {
                AppID = "org.tizen.apps",
            });

            pinnedAppsInfo.Add(new AppShortcutInfo()
            {
                AppID = "org.tizen.home",
            });

            return pinnedAppsInfo;
        }

        public static async Task<IEnumerable<AppShortcutInfo>> Read()
        {
            IFileSystemAPIs fileSystem = DependencyService.Get<IFileSystemAPIs>();

            if (fileSystem.IsFileExist(storagePath) == false)
            {
                // TODO : Modify default pinned Apps
                DebuggingUtils.Err("Set Default Pinned Apps" + storagePath);
                List<AppShortcutInfo> result = GetSampleList();
                Write(result);
                return result;
            }

            for (int i = 0; i < 5; i++)
            {
                if (fileSystem.IsFileReady(storagePath))
                {
                    break;
                }
                else if (i >= 4)
                {
                    DebuggingUtils.Err("Can't open storage" + storagePath);
                    return new List<AppShortcutInfo>();
                }

                await Task.Delay(100);
                DebuggingUtils.Dbg("[" + i + "/5] Waiting for Writting" + storagePath);
            }

            using (Stream fileStream = fileSystem.OpenFile(storagePath, UtilFileMode.Open))
            {
                Debug.Assert(fileStream != null);

                XmlSerializer serializer = new XmlSerializer(typeof(List<AppShortcutInfo>));
                StreamReader streamReader = new StreamReader(fileStream);
                List<AppShortcutInfo> list = (List<AppShortcutInfo>)serializer.Deserialize(streamReader);

                return list;
            }
        }

        public static bool Write(IEnumerable<AppShortcutInfo> pinnedAppInfo)
        {
            IFileSystemAPIs fileSystem = DependencyService.Get<IFileSystemAPIs>();

            using (Stream fileStream = fileSystem.OpenFile(storagePath, UtilFileMode.Create))
            {
                Debug.Assert(fileStream != null);

                XmlSerializer serializer = new XmlSerializer(typeof(List<AppShortcutInfo>));
                StreamWriter streamWriter = new StreamWriter(fileStream);
                serializer.Serialize(streamWriter, pinnedAppInfo);
                streamWriter.Flush();
            }

            return true;
        }

        public void AddFileSystemChangedListener(EventHandler<EventArgs> eventListener)
        {
            fileSystemWatcher.CustomChanged += eventListener;
        }
    }
}
