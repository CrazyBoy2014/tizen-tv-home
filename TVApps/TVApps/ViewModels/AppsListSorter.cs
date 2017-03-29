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

using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Utils;
using System.Collections.Generic;

namespace TVApps.ViewModels
{
    /// <summary>
    /// A class for sorting list of AppShorcutInfo in AppsHolder
    /// </summary>
    internal class AppsListSorter
    {
        /// <summary>
        /// A method compares two labels of AppShortcutInfo
        /// Sorts AppShortcutInfo by label in ascending
        /// </summary>
        /// <param name="left">A AppShortcutInfo to be compared with right</param>
        /// <param name="right">A AppShortcutInfo to be compared with left</param>
        /// <returns>
        /// left precedes right, return lesser than 0.
        /// left follows right, return greater than 0.
        /// </returns>
        /// <see cref="string.CompareTo(string)"/>
        private static int SortByLabelAscending(AppShortcutInfo left, AppShortcutInfo right)
        {
            return left.CurrentStateDescription.Label.CompareTo(right.CurrentStateDescription.Label);
        }

        /// <summary>
        /// A method compares two labels of AppShortcutInfo
        /// Sorts AppShortcutInfo by label in descending
        /// </summary>
        /// <param name="left">A AppShortcutInfo to be compared with right</param>
        /// <param name="right">A AppShortcutInfo to be compared with left</param>
        /// <returns>
        /// If left precedes right, return greater than 0.
        /// If left follows right, return lesser than 0.
        /// </returns>
        /// <see cref="string.CompareTo(string)"/>
        private static int SortByLabelDescending(AppShortcutInfo left, AppShortcutInfo right)
        {
            return left.CurrentStateDescription.Label.CompareTo(right.CurrentStateDescription.Label) * -1;
        }

        /// <summary>
        /// A method compares two installed dates of AppShortcutInfo
        /// Sorts AppShortcutInfo by installed date in descending
        /// </summary>
        /// <param name="left">A AppShortcutInfo to be compared with right</param>
        /// <param name="right">A AppShortcutInfo to be compared with left</param>
        /// <returns>
        /// If left precedes right, return greater than 0.
        /// If left follows right, return lesser than 0.
        /// </returns>
        /// <see cref="System.DateTime.CompareTo(System.DateTime)"/>
        private static int SortByRecentlyInstalled(AppShortcutInfo left, AppShortcutInfo right)
        {
            return left.Installed.CompareTo(right.Installed) * -1;
        }

        /// <summary>
        /// A method compares two last used dates of AppShortcutInfo
        /// Sorts AppShortcutInfo by last used date in descending
        /// </summary>
        /// <param name="left">A AppShortcutInfo to be compared with right</param>
        /// <param name="right">A AppShortcutInfo to be compared with left</param>
        /// <returns>
        /// If left precedes right, return greater than 0.
        /// If left follows right, return lesser than 0.
        /// </returns>
        /// <see cref="System.DateTime.CompareTo(System.DateTime)"/>
        private static int SortByRecentlyUsed(AppShortcutInfo left, AppShortcutInfo right)
        {
            return left.LastUsed.CompareTo(right.LastUsed) * -1;
        }

        /// <summary>
        /// A method sorts list by parameter
        /// </summary>
        /// <param name="sortOption">A flag indicates how to sort</param>
        /// <param name="list">A list to be sorted</param>
        public static void GetSortedAppsList(SortingOptions sortOption, ref List<AppShortcutInfo> list)
        {
            DebuggingUtils.Dbg("GetSortedAppsList, option = " + sortOption.ToString());
            switch (sortOption)
            {
                case SortingOptions.RecentlyInstalled:
                    list.Sort(SortByRecentlyInstalled);
                    break;
                case SortingOptions.RecentlyUsed:
                    list.Sort(SortByRecentlyUsed);
                    break;
                case SortingOptions.Descending:
                    list.Sort(SortByLabelDescending);
                    break;
                case SortingOptions.Ascending:
                default:
                    list.Sort(SortByLabelAscending);
                    break;
            }
        }
    }
}
