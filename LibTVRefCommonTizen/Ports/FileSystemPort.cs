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

using Tizen;
using Tizen.Applications;
using LibTVRefCommonPortable.Utils;

namespace LibTVRefCommonTizen.Ports
{
    public class FileSystemPort : IFileSystemAPIs
    {
        public Stream OpenFile(string filePath, UtilFileMode mode)
        {
            Stream fileStream = null;
            DebuggingPort.D("[" + mode.ToString() + "] Opening the file, " + filePath);
            try
            {
                fileStream = new FileStream(filePath, (FileMode)mode);
            }
            catch (Exception exception)
            {
                DebuggingPort.E("Exception!! " + exception.Message);
            }

            return fileStream;
        }

        public void Flush(Stream stream)
        {
            var fileStream = stream as FileStream;
            fileStream.Flush();
        }

        public void CloseFile(Stream stream)
        {
            var fileStream = stream as FileStream;
            fileStream.Dispose();
        }

        public bool IsFileExist(String fileName)
        {
            return File.Exists(fileName);
        }

        public bool IsFileReady(String fileName)
        {
            try
            {
                using (FileStream inputStream = File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    if (inputStream.Length > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
