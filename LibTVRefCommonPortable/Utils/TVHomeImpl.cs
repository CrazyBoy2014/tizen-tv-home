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

using LibTVRefCommonPortable.Models;

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// A main instance class of the TVHome, TVApps to providing the Model functions.
    /// This class is a kind of the Singleton class and includes major Model classes
    /// such as the AppShortcutController, the RecentShortcutController, and the SettingShortcutcontroller
    /// that are providing major functions related with TVHome, TVApps using scenarios.
    /// </summary>
    /// <see cref="AppShortcutController"/>
    /// <see cref="RecentShortcutController"/>
    /// <see cref="SettingShortcutController"/>
    public class TVHomeImpl : ITVHome
    {
        /// <summary>
        /// A instance of the TVHomeImpl
        /// </summary>
        private static readonly TVHomeImpl instance = new TVHomeImpl();

        /// <summary>
        /// A instance of the TVHomeImpl
        /// </summary>
        public static ITVHome GetInstance
        {
            get
            {
                return instance;
            }
        }

        /// <summary>
        /// A constructor of TVHomeImpl
        /// Initializes Model implementations.
        /// </summary>
        private TVHomeImpl()
        {

        }

        /// <summary>
        /// A instance of the AppShortcutController
        /// </summary>
        private static readonly AppShortcutController appShortcutController = new AppShortcutController();
        public AppShortcutController AppShortcutControllerInstance
        {
            get
            {
                return appShortcutController;
            }
        }

        /// <summary>
        /// A instance of the RecentShortcutController
        /// </summary>
        private static readonly RecentShortcutController recentShortcutController = new RecentShortcutController();
        public RecentShortcutController RecentShortcutControllerInstance
        {
            get
            {
                return recentShortcutController;
            }
        }

        /// <summary>
        /// A instance of the SettingShortcutController
        /// </summary>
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
