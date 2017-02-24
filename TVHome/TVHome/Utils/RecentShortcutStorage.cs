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
using TVHome.DataModels;

namespace TVHome.Utils
{
    public class RecentShortcutStorage
    {
        public RecentShortcutStorage()
        {

        }

        public static bool Create()
        {
            return false;
        }

        public static RecentShortcutInfo Read(string key)
        {
            RecentShortcutInfo recentShortcutInfo = new RecentShortcutInfo();
            return recentShortcutInfo;
        }

        public static IEnumerable<RecentShortcutInfo> Read()
        {
            List<RecentShortcutInfo> list = new List<RecentShortcutInfo>();

            return list;
        }

        public static bool Update(ShortcutInfo shortcut)
        {
            // 받은 인자는 조정이 필요함.
            return false;
        }

        public static void Delete(ShortcutInfo shortcut)
        {
            // 받은 인자는 조정이 필요함.
        }

        public static void DeleteAll()
        {
            // 받은 인자는 조정이 필요함.
        }
    }
}
