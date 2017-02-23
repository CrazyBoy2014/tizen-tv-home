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
using TVHome.DataModels;
using TVHome.Utils;

namespace TVHome.Models
{
    public class AppShortcutController
    {

        public AppShortcutController()
        {

        }

        public bool Remove(AppShortcutInfo shortcut)
        {
            if (AppShortcutStorage.Instance.Delete(shortcut))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool ChangeOrder(AppShortcutInfo shortcut)
        {
            return false;
        }

        public IEnumerable<AppShortcutInfo> GetPackageList()
        {
            IEnumerable<AppShortcutInfo> appList = AppShortcutStorage.Instance.Read();
            return appList;
        }

        public AppShortcutInfo GetItem(string name)
        {
            AppShortcutInfo shortcutInfo = AppShortcutStorage.Instance.Read(name);
            return shortcutInfo;
        }

        private bool AddAppShortcutChangedListener()
        {
            // TODO : register to Tizen app framework to get notification of app list change.
            return false;
        }

        public void AddFileSystemChangedListener(EventHandler<EventArgs> eventListener)
        {
            if (AppShortcutStorage.Instance != null)
            {
                AppShortcutStorage.Instance.AddFileSystemChangedListener(eventListener);
            }
            else
            {
                DebuggingUtils.Dbg("AppShortcutStorage Instance is NULL");
            }
        }
    }
}
