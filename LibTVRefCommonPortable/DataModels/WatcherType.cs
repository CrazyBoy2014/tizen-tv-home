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

namespace LibTVRefCommonPortable.DataModels
{
    /// <summary>
    /// A File Watcher type enumeration.
    /// </summary>
    public enum WatcherType
    {
        /// <summary>
        /// The creation of a file or folder.
        /// </summary>
        Created = 1,
        /// <summary>
        /// The deletion of a file or folder.
        /// </summary>
        Deleted = 2,
        /// <summary>
        /// The change of a file or folder. The types of changes include: changes to size,
        /// attributes, security settings, last write, and last access time.
        /// </summary>
        Changed = 4,
        /// <summary>
        /// The renaming of a file or folder.
        /// </summary>
        Renamed = 8,
        /// <summary>
        /// The creation, deletion, change, or renaming of a file or folder.
        /// </summary>
        All = 15
    }
}
