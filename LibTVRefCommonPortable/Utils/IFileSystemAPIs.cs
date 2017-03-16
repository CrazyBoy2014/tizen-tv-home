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
    //
    // 요약:
    //     운영 체제에서 파일을 여는 방법을 지정합니다.
    public enum UtilFileMode
    {
        CreateNew = 1,
        Create = 2,
        Open = 3,
        OpenOrCreate = 4,
        Truncate = 5,
        Append = 6
    }

    public interface IFileSystemAPIs
    {
        Stream OpenFile(string filePath, UtilFileMode mode);

        void Flush(Stream stream);

        void CloseFile(Stream stream);

        bool IsFileExist(String fileName);

        bool IsFileReady(String fileName);
    }
}
