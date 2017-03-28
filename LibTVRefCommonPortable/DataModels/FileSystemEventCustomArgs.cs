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

namespace LibTVRefCommonPortable.DataModels
{
    /// <summary>
    /// A class contains file system event arguments.
    /// </summary>
    public class FileSystemEventCustomArgs : EventArgs
    {
        /// <summary>
        /// Initializes a new instance of the System.IO.FileSystemEventArgs class.
        /// </summary>
        /// <param name="changeType">One of the System.IO.WatcherChangeTypes values, which represents the kind of change detected in the file system.</param>
        /// <param name="directory">The root directory of the affected file or directory.</param>
        /// <param name="name">The name of the affected file or directory.</param>
        public FileSystemEventCustomArgs(WatcherType changeType, string directory, string name)
        {
            ChangeType = changeType;
            FullPath = directory;
            Name = name;
        }

        /// <summary>
        /// Gets the type of directory event that occurred.
        /// One of the System.IO.WatcherChangeTypes values that represents the kind of change 
        /// detected in the file system.
        /// </summary>
        public WatcherType ChangeType { set; get; }

        /// <summary>
        /// Gets the fully qualifed path of the affected file or directory.
        /// The path of the affected file or directory.
        /// </summary>
        public string FullPath { set; get; }

        /// <summary>
        /// Gets the name of the affected file or directory.
        /// The name of the affected file or directory.
        /// </summary>
        public string Name { set; get; }
    }
}