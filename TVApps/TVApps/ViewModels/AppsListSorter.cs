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

using LibTVRefCommmonPortable.DataModels;
using LibTVRefCommmonPortable.Utils;
using System.Collections.Generic;

namespace TVApps.ViewModels
{
    internal class AppsListSorter
    {

        private static int SortByLabelAscending(AppShortcutInfo left, AppShortcutInfo right)
        {
            return left.CurrentStateDescription.Label.CompareTo(right.CurrentStateDescription.Label);
        }

        private static int SortByLabelDescending(AppShortcutInfo left, AppShortcutInfo right)
        {
            return left.CurrentStateDescription.Label.CompareTo(right.CurrentStateDescription.Label) * -1;
        }

        private static int SortByRecentlyInstalled(AppShortcutInfo left, AppShortcutInfo right)
        {
            return left.Installed.CompareTo(right.Installed) * -1;
        }

        private static int SortByRecentlyUsed(AppShortcutInfo left, AppShortcutInfo right)
        {
            return left.LastUsed.CompareTo(right.LastUsed) * -1;
        }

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
