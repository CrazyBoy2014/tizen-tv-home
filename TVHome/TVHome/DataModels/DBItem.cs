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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TVHome.DataModels
{
    public class DBItem : IDBItem
    {
        IDictionary<int, string> itemProperties = new Dictionary<int, string>();

        public IDictionary<int, string> ItemProperties
        {
            get
            {
                return itemProperties;
            }

            set
            {
                if (itemProperties != null)
                {
                    itemProperties = value;
                }
            }
        }

        public void Add(int key, string value)
        {
            itemProperties?.Add(key, value);
        }

        public void SetDBItem(IDBItem item)
        {
            throw new NotImplementedException();
        }

        public void SetColumnValue(int idx, string value)
        {
            if (idx > ItemProperties.Count)
            {
                return;
            }

            ItemProperties.Remove(idx);
            ItemProperties.Add(new KeyValuePair<int, string>(idx, value));
        }

        public string GetColumnValue(int idx)
        {
            if (idx > ItemProperties.Count)
            {
                return "";
            }

            string value;
            if (ItemProperties.TryGetValue(idx, out value))
            {
                return value;
            }

            return "";
        }

        public IEnumerable<string> GetColumnValues()
        {
            throw new NotImplementedException();
        }
    }
}
