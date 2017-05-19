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
using System.Runtime.InteropServices;
using LibTVRefCommonPortable.Utils;
using Xamarin.Forms.Platform.Tizen.Native;


namespace LibTVRefCommonTizen.Ports
{
    /// <summary>
    /// Handles the SystemSettings APIs
    /// </summary>
    public class SystemSettingsPort : ISystemSettings
    {
        public static readonly int ErrorNone = 0;
        public static readonly string KeyModelName = "http://tizen.org/system/model_name";

        internal class SystemInfo
        {
            [DllImport("libcapi-system-info.so.0", EntryPoint = "system_info_get_platform_string", CallingConvention = CallingConvention.Cdecl)]
            internal static extern int SystemInfoGetPlatformString(string key, out string value);
        }

        /// <summary>
        /// A method for getting system model name.
        /// </summary>
        /// <param name="modelName">The system model name</param>
        /// <returns>The result whether getting the modelName is done</returns>
        public bool GetSystemModelName(out string modelName)
        {
            if (SystemInfo.SystemInfoGetPlatformString(KeyModelName, out modelName) != ErrorNone)
            {
                modelName = "";
                return false;
            }

            return true;
        }
    }
}
