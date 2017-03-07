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

namespace LibTVRefCommmonPortable.DataModels
{
    public class FileSystemEventCustomArgs : EventArgs
    {
        //
        // Summary:
        //     Initializes a new instance of the System.IO.FileSystemEventArgs class.
        //
        // Parameters:
        //   changeType:
        //     One of the System.IO.WatcherChangeTypes values, which represents the kind of
        //     change detected in the file system.
        //
        //   directory:
        //     The root directory of the affected file or directory.
        //
        //   name:
        //     The name of the affected file or directory.
        public FileSystemEventCustomArgs(WatcherType changeType, string directory, string name)
        {
            ChangeType = changeType;
            FullPath = directory;
            Name = name;
        }

        //
        // Summary:
        //     Gets the type of directory event that occurred.
        //
        // Returns:
        //     One of the System.IO.WatcherChangeTypes values that represents the kind of change
        //     detected in the file system.
        public WatcherType ChangeType { set; get; }
        //
        // Summary:
        //     Gets the fully qualifed path of the affected file or directory.
        //
        // Returns:
        //     The path of the affected file or directory.
        public string FullPath { set; get; }
        //
        // Summary:
        //     Gets the name of the affected file or directory.
        //
        // Returns:
        //     The name of the affected file or directory.
        public string Name { set; get; }
    }
}