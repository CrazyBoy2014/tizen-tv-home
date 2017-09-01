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

namespace LibTVRefCommonTizen.Ports
{
    /// <summary>
    /// Handles FileSystem APIs
    /// </summary>
    public class FileSystemPort : IFileSystemAPIs
    {
        /// <summary>
        /// A directory path which should be used for app data storing.
        /// </summary>
        public static string AppDataStroagePath { private get; set; }

        /// <summary>
        /// A property of AppDataStroagePath to be exported to PCL.
        /// </summary>
        public string AppDataStorage
        {
            get
            {
                return AppDataStroagePath ?? "";
            }
        }

        public static string AppResourceStoragePath { private get; set; }

        public string AppResourceStorage
        {
            get
            {
                return AppResourceStoragePath ?? "";
            }
        }

        /// <summary>
        /// A directory path which should be used for sharing between apps.
        /// </summary>
        public static string PlatformShareStroagePath { private get; set; }

        /// <summary>
        /// A property of PlatformShareStroagePath to be exported to PCL.
        /// </summary>
        public string PlatformShareStorage
        {
            get
            {
                return PlatformShareStroagePath ?? "";
            }
        }

        /// <summary>
        /// Opens the given file
        /// </summary>
        /// <param name="filePath">A relative or absolute path for the file that the current FileStream object will encapsulate</param>
        /// <param name="mode">A constant that determines how to open or create the file</param>
        /// <returns>A generic view of a sequence of bytes</returns>
        public Stream OpenFile(string filePath, UtilFileMode mode)
        {
            Stream fileStream = null;
            DbgPort.D("[" + mode.ToString() + "] Opening the file, " + filePath);
            try
            {
                fileStream = new FileStream(filePath, (FileMode)mode);
            }
            catch (Exception exception)
            {
                DbgPort.E("Exception!! " + exception.Message);
            }

            return fileStream;
        }

        /// <summary>
        /// Flushes the given steam
        /// </summary>
        /// <param name="stream">The stream to flush</param>
        public void Flush(Stream stream)
        {
            var fileStream = stream as FileStream;
            fileStream.Flush();
        }

        /// <summary>
        /// Closes the given stream
        /// </summary>
        /// <param name="stream">The stream to close</param>
        public void CloseFile(Stream stream)
        {
            var fileStream = stream as FileStream;
            fileStream.Dispose();
        }

        /// <summary>
        /// Checks whether the given file exist
        /// </summary>
        /// <param name="fileName">The file to check</param>
        /// <returns>
        /// true if the caller has the required permissions and path contains the name of an existing file, otherwise, false
        /// </returns>
        /// <remarks>
        /// https://msdn.microsoft.com/en-us/library/system.io.file.exists(v=vs.110).aspx
        /// </remarks>
        public bool IsFileExist(String fileName)
        {
            return File.Exists(fileName);
        }

        /// <summary>
        /// Checks whether the given file ready
        /// </summary>
        /// <param name="fileName">The file to check</param>
        /// <returns>
        /// true if the file is ready to open, otherwise, false
        /// </returns>
        /// <remarks>
        /// https://msdn.microsoft.com/en-us/library/y973b725(v=vs.110).aspx
        /// </remarks>
        public bool IsFileReady(String fileName)
        {
            try
            {
                using (FileStream inputStream = File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    return (inputStream.Length > 0) ? true : false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
