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

using System.Collections.Generic;
using LibTVRefCommonPortable.DataModels;
using Xamarin.Forms;

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// A class to manage the Recent Shortcuts.
    /// </summary>
    public class RecentShortcutStorage
    {
        /// <summary>
        /// A method creates the Recent Shortcut.
        /// </summary>
        /// <returns>A status of Recent Shortcut creation.</returns>
        public static bool Create()
        {
            // TODO : make a recent content
            return false;
        }

        /// <summary>
        /// A method provides a Recent Shortcut information which is matched with the given key.
        /// </summary>
        /// <param name="key">A recent shortcut's ID</param>
        /// <returns>A Recent Shortcut Infomation</returns>
        public static RecentShortcutInfo Read(string key)
        {
            RecentShortcutInfo recentShortcutInfo = new RecentShortcutInfo();
            return recentShortcutInfo;
        }

        /// <summary>
        /// A method provides all Recent Shortcuts' information list.
        /// </summary>
        /// <returns>a Recent Shortcut information list.</returns>
        public static IEnumerable<RecentShortcutInfo> Read()
        {
            List<RecentShortcutInfo> list = new List<RecentShortcutInfo>();

            return list;
        }

        /// <summary>
        /// A method updates a Recent Shortcut.
        /// </summary>
        /// <param name="shortcut">A recent Shortcut</param>
        /// <returns>A status of update.</returns>
        public static bool Update(ShortcutInfo shortcut)
        {
            return false;
        }

        /// <summary>
        /// A method deletes a Recent Shortcut.
        /// </summary>
        /// <param name="shortcut">A recent Shortcut</param>
        public static void Delete(string appId)
        {
            IApplicationManagerAPIs applicationManagerPort = DependencyService.Get<IApplicationManagerAPIs>();
            applicationManagerPort.DeleteRecentApplication(appId);
        }

        /// <summary>
        /// A method deletes all Recent Shortcuts.
        /// </summary>
        public static void DeleteAll()
        {
            IApplicationManagerAPIs applicationManagerPort = DependencyService.Get<IApplicationManagerAPIs>();
            applicationManagerPort.DeleteAllRecentApplication();
        }
    }
}
