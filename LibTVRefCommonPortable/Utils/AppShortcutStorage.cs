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
    /// <summary>
    /// A class manages App Shortcuts by using subsystem.
    /// </summary>
    public class AppShortcutStorage
    {
        /// <summary>
        /// A storage path.
        /// </summary>
        private static String StoragePath;

        /// <summary>
        /// A file system watcher which checks if the targeted storage is changed.
        /// </summary>
        private static IFileSystemWatcherAPIs fileSystemWatcher = DependencyService.Get<IFileSystemWatcherAPIs>();

        /// <summary>
        /// An instance of AppShortcutStorage.
        /// </summary>
        private static AppShortcutStorage instance = new AppShortcutStorage();

        /// <summary>
        /// An instance of AppShortcutStorage.
        /// </summary>
        public static AppShortcutStorage Instance
        {
            get { return instance; }
        }

        /// <summary>
        /// A constructor of AppShortcutStorage.
        /// </summary>
        private AppShortcutStorage()
        {
            // TODO : Make this working properly, an accessing below directory is not permitted.
            //return DependencyService.Get<IFileSystemAPIs>()?.AppDataStorage + "pinned_apps_info.xml";
            StoragePath = DependencyService.Get<IFileSystemAPIs>()?.PlatformShareStorage + "pinned_apps_info.xml";

            fileSystemWatcher.Run();
        }

        /// <summary>
        /// A method provides an app Shortcut list.
        /// </summary>
        /// <returns>An app Shortcut list.</returns>
        public static async Task<IEnumerable<AppShortcutInfo>> Read()
        {
            IFileSystemAPIs fileSystem = DependencyService.Get<IFileSystemAPIs>();

            if (fileSystem.IsFileExist(StoragePath) == false)
            {
                DebuggingUtils.Err("Set Default Pinned Apps" + StoragePath);
                List<AppShortcutInfo> result = new List<AppShortcutInfo>();
                Write(result);
                return result;
            }

            for (int i = 0; i < 5; i++)
            {
                if (fileSystem.IsFileReady(StoragePath))
                {
                    break;
                }
                else if (i >= 4)
                {
                    DebuggingUtils.Err("Can't open storage" + StoragePath);
                    return new List<AppShortcutInfo>();
                }

                await Task.Delay(100);
                DebuggingUtils.Dbg("[" + i + "/5] Waiting for Writing" + StoragePath);
            }

            using (Stream fileStream = fileSystem.OpenFile(StoragePath, UtilFileMode.Open))
            {
                Debug.Assert(fileStream != null);

                XmlSerializer serializer = new XmlSerializer(typeof(List<AppShortcutInfo>));
                StreamReader streamReader = new StreamReader(fileStream);
                List<AppShortcutInfo> list = (List<AppShortcutInfo>)serializer.Deserialize(streamReader);

                return list;
            }
        }

        /// <summary>
        /// A method updates App Shortcuts of the storage
        /// </summary>
        /// <param name="pinnedAppInfo">An app Shortcuts that pinned by a user.</param>
        /// <returns>A status of storage update.</returns>
        public static bool Write(IEnumerable<AppShortcutInfo> pinnedAppInfo)
        {
            IFileSystemAPIs fileSystem = DependencyService.Get<IFileSystemAPIs>();

            using (Stream fileStream = fileSystem.OpenFile(StoragePath, UtilFileMode.Create))
            {
                Debug.Assert(fileStream != null);

                XmlSerializer serializer = new XmlSerializer(typeof(List<AppShortcutInfo>));
                StreamWriter streamWriter = new StreamWriter(fileStream);
                serializer.Serialize(streamWriter, pinnedAppInfo);
                streamWriter.Flush();
            }

            return true;
        }

        /// <summary>
        /// A method sets an event listener for the storage watcher
        /// </summary>
        /// <param name="eventListener">An event handler for the storage event </param>
        public void AddStorageChangedListener(EventHandler<EventArgs> eventListener)
        {
            fileSystemWatcher.CustomChanged += eventListener;
        }
    }
}
