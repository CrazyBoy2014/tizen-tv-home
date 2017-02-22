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

using TVHome.Models;

namespace TVHome.Utils
{
    public class TVHomeImpl : ITVHome
    {
        private static readonly TVHomeImpl instance = new TVHomeImpl();
        public static ITVHome GetInstance
        {
            get
            {
                return instance;
            }
        }

        private TVHomeImpl()
        {

        }

        private static readonly AppShortcutController appShortcutController = new AppShortcutController();
        public AppShortcutController AppShortcutControllerInstance
        {
            get
            {
                return appShortcutController;
            }
        }

        private static readonly RecentShortcutController recentShortcutController = new RecentShortcutController();
        public RecentShortcutController RecentShortcutControllerInstance
        {
            get
            {
                return recentShortcutController;
            }
        }

        private static readonly SettingShortcutController settingShortcutController = new SettingShortcutController();
        public SettingShortcutController SettingShortcutControllerInstance
        {
            get
            {
                return settingShortcutController;
            }
        }
    }
}
