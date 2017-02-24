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

namespace TVHome.DataModels
{
    public class AppShortcutInfo : ShortcutInfo, IDBItem
    {
        public string ID
        {
            get;
            set;
        }

        public string PackageID
        {
            get;
            set;
        }

        public string AppID
        {
            get;
            set;
        }

        public string AppName
        {
            get;
            set;
        }

        public override void UpdateState()
        {
            SetCurrentState("default");
        }

        public void SetDBItem(IDBItem item)
        {
            int idx = 0;
            foreach (var column in item.GetColumnValues())
            {
                SetColumnValue(idx++, column);
            }
        }

        public string GetColumnValue(int idx)
        {
            switch (idx)
            {
                case 0: return ID;
                case 1: return PackageID;
                case 2: return AppID;
                case 3: return AppName;
            }

            return "";
        }

        public void SetColumnValue(int idx, string value)
        {
            switch (idx)
            {
                case 0:
                    ID = value;
                    break;
                case 1:
                    PackageID = value;
                    break;
                case 2:
                    AppID = value;
                    break;
                case 3:
                    AppName = value;
                    break;
            }
        }

        public IEnumerable<string> GetColumnValues()
        {
            return new List<string>()
            {
                ID,
                PackageID,
                AppID,
                AppName,
            };
        }
    }
}
