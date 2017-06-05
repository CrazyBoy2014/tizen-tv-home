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
using LibTVRefCommonPortable.Utils;


namespace LibTVRefCommonPortable.Models
{
    /// <summary>
    /// A class provides Recent Shortcut information to the ViewModel
    /// The Recent Shortcut can be an app which is recently used and
    /// a content which is recently consumed in the TV.
    /// </summary>
    public class RecentShortcutController
    {
        /// <summary>
        /// A method removes a Recent Shortcut.
        /// </summary>
        /// <param name="appId">a Recent Shortcut's appId to be removed.</param>
        public void Remove(string appId)
        {
            RecentShortcutStorage.Delete(appId);
        }

        /// <summary>
        /// A method removes all Recent Shortcuts.
        /// </summary>
        public void RemoveAll()
        {
            RecentShortcutStorage.DeleteAll();
        }

        /// <summary>
        /// A method provides a Recent Shortcut list.
        /// </summary>
        /// <returns>A Recent Shortcut list.</returns>
        public IEnumerable<RecentShortcutInfo> GetList()
        {
            return RecentShortcutStorage.Read();
        }
    }
}
