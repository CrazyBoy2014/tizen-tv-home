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
using System.Collections;
using System.Collections.Generic;
using LibTVRefCommonPortable.DataModels;

namespace LibTVRefCommonPortable.Models
{
    public class SettingShortcutController
    {
        private List<ShortcutInfo> settingShortcutList = new List<ShortcutInfo>();

        public SettingShortcutController()
        {
            // TODO : read from file!!!
            ShortcutInfo settings = SettingShortcutFactory.Get(SettingID.SETTINGS);
            settingShortcutList.Add(settings);

            ShortcutInfo wifi = SettingShortcutFactory.Get(SettingID.WiFi);
            settingShortcutList.Add(wifi);

            ShortcutInfo bt = SettingShortcutFactory.Get(SettingID.BLUETOOTH);
            settingShortcutList.Add(bt);

            // TODO : Provides list of SettingShortcuts
        }

        public IEnumerable<ShortcutInfo> GetList()
        {
            return new List<ShortcutInfo>(settingShortcutList);
        }

    }
}
