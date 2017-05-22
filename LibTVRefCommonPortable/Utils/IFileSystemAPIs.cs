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
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// An enumeration for the file open mode.
    /// </summary>
    public enum UtilFileMode
    {
        CreateNew = 1,
        Create = 2,
        Open = 3,
        OpenOrCreate = 4,
        Truncate = 5,
        Append = 6
    }

    /// <summary>
    /// An interface for the file operations
    /// </summary>
    public interface IFileSystemAPIs
    {
        /// <summary>
        /// A directory path which should be used for app data storing.
        /// </summary>
        string AppDataStorage
        {
            get;
        }

        /// <summary>
        /// A directory path which should be used for app resource storing.
        /// </summary>
        string AppResourceStorage
        {
            get;
        }

        /// <summary>
        /// A directory path which should be used for sharing between apps.
        /// </summary>
        string PlatformShareStorage
        {
            get;
        }

        /// <summary>
        /// A method opens a file on the given mode.
        /// </summary>
        /// <param name="filePath">A file path</param>
        /// <param name="mode">An opening mode</param>
        /// <returns>A file descriptor</returns>
        Stream OpenFile(string filePath, UtilFileMode mode);

        /// <summary>
        /// A method flushing the stream to write remains.
        /// </summary>
        /// <param name="stream">A file descriptor</param>
        void Flush(Stream stream);

        /// <summary>
        /// A method closes the file.
        /// </summary>
        /// <param name="stream">A file descriptor</param>
        void CloseFile(Stream stream);

        /// <summary>
        /// A method checks if a file existence in the file system.
        /// </summary>
        /// <param name="filePath">A file path</param>
        /// <returns>An existence of the file</returns>
        bool IsFileExist(String filePath);

        /// <summary>
        /// A method checks if file is read to use.
        /// </summary>
        /// <param name="filePath">A file path</param>
        /// <returns>A status of ready</returns>
        bool IsFileReady(String filePath);
    }
}
