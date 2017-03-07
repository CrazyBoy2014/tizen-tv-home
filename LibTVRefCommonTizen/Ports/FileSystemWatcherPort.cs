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
using System.IO;
using LibTVRefCommmonPortable.Utils;
using LibTVRefCommmonPortable.DataModels;

namespace LibTVRefCommonTizen.Ports
{
    public class FileSystemWatcherPort : IFileSystemWatcherAPIs
    {
        static FileSystemWatcher watcher;
        public event EventHandler<EventArgs> CustomChanged;
        private FileSystemEventCustomArgs args;

        public void Run()
        {
            watcher = new FileSystemWatcher();
            watcher.Path = "/opt/usr/home/owner/share/";
            watcher.NotifyFilter = NotifyFilters.LastAccess | NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.Size;
            watcher.Filter = "apinnedapp.xml";

            watcher.Created += new FileSystemEventHandler(WatcherChanged);
            watcher.Changed += new FileSystemEventHandler(WatcherChanged);
            watcher.Deleted += new FileSystemEventHandler(WatcherChanged);
            watcher.IncludeSubdirectories = true;
            watcher.EnableRaisingEvents = true;
        }

        private void WatcherChanged(object sender, FileSystemEventArgs e)
        {
            args = new FileSystemEventCustomArgs((WatcherType)e.ChangeType, e.FullPath, e.Name);
            if (e.ChangeType.Equals(WatcherChangeTypes.Changed))
            {
                CustomChanged(this, args);
            }

            DebuggingPort.D(e.ChangeType + ", " + e.Name);
        }
    }
}
