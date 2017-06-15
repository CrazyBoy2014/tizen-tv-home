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
using LibTVRefCommonPortable.Utils;
using LibTVRefCommonPortable.DataModels;

namespace LibTVRefCommonTizen.Ports
{
    /// <summary>
    /// Handles FileSystemWatcher APIs
    /// </summary>
    public class FileSystemWatcherPort : IFileSystemWatcherAPIs
    {
        static FileSystemWatcher watcher;
        public event EventHandler<EventArgs> CustomChanged;
        private FileSystemEventCustomArgs args;

        /// <summary>
        /// Listens to the file system change notifications and raises events when a directory, or file in a directory, changes
        /// If the 'pinned_apps_info.xml' is created, changed, or deleted, invokes event handler method
        /// </summary>
        /// <param name="path">A file path which has the target file</param>
        /// <param name="fileName">A file name to be watching</param>
        /// <remarks>
        /// https://msdn.microsoft.com/en-us/library/system.io.filesystemwatcher(v=vs.110).aspx
        /// </remarks>
        public void Run(String path, String fileName)
        {
            if (File.Exists(path + fileName) == false)
            {
                DbgPort.E("Watching File is not exist!!!" + path + fileName);
            }

            watcher = new FileSystemWatcher();
            watcher.Path = path;
            watcher.NotifyFilter = NotifyFilters.LastWrite;
            watcher.Filter = fileName;

            watcher.Created += new FileSystemEventHandler(WatcherChanged);
            watcher.Changed += new FileSystemEventHandler(WatcherChanged);
            watcher.Deleted += new FileSystemEventHandler(WatcherChanged);
            watcher.IncludeSubdirectories = true;
            watcher.EnableRaisingEvents = true;
        }

        /// <summary>
        /// Represents the method that will handle the Changed, Created, or Deleted event of a FileSystemWatcher class
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The FileSystemEventArgs that contains the event data</param>
        /// <remarks>
        /// https://msdn.microsoft.com/en-us/library/system.io.filesystemeventhandler(v=vs.110).aspx
        /// </remarks>
        private void WatcherChanged(object sender, FileSystemEventArgs e)
        {
            args = new FileSystemEventCustomArgs((WatcherType)e.ChangeType, e.FullPath, e.Name);
            if (e.ChangeType.Equals(WatcherChangeTypes.Changed))
            {
                CustomChanged.Invoke(this, args);
            }

            DbgPort.D(e.ChangeType + ", " + e.Name);
        }
    }
}
