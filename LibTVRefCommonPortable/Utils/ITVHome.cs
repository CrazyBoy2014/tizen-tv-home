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
    /// A interface for the TVHomeImpl class
    /// The Models' instances in the TVHomeImpl class,
    /// so to use the Models from other files, it should access the instance of the TVHomeImpl.
    /// To reduce dependency between the TVHome and any other file,
    /// the instance of the TVHomeImpl will be provided as a ITVHome interface.
    /// </summary>
    public interface ITVHome
    {
        /// <summary>
        /// A instance of the AppShortcutController
        /// </summary>
        /// <see cref="AppShortcutController"/>
        AppShortcutController AppShortcutControllerInstance
        {
            get;
        }

        /// <summary>
        /// A instance of the RecentShortcutController
        /// </summary>
        /// <see cref="RecentShortcutController"/>
        RecentShortcutController RecentShortcutControllerInstance
        {
            get;
        }

        /// <summary>
        /// A instance of the SettingShortcutController
        /// </summary>
        /// <see cref="SettingShortcutController"/>
        SettingShortcutController SettingShortcutControllerInstance
        {
            get;
        }
    }
}
