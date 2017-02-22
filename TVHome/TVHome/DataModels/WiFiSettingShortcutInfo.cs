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

namespace TVHome.DataModels
{
    public class WiFiSettingShortcutInfo : ShortcutInfo
    {
        public void RegisterSettingStateChangeListener()
        {
            // Register Wi-Fi status change listener
            throw new NotImplementedException();
        }

        public override void UpdateState()
        {
            // 1. Check Current Wi-Fi Status.

            // 2. Set Description
            SetCurrentState("off");
        }
    }
}
