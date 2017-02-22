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

using Xamarin.Forms.Platform.Tizen.Native;
using Tizen;
using TVHome.Utils;
using System;

namespace TVHome.TizenTV.Ports
{
    class WifiModulePort : IWifiAPIs
    {

        public void WifiOff()
        {
            DebuggingUtils.Dbg("WiFi is OFF");
        }

        public void WifiOn()
        {
            DebuggingUtils.Dbg("WiFi is ON");
        }

        public void LaunchWifiSetting()
        {
            DebuggingUtils.Dbg("WiFi setting is launched");
        }
    }
}