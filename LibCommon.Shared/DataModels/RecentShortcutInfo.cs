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
using System.Collections;

namespace LibTVRefCommonPortable.DataModels
{
    /// <summary>
    /// Types for recent shortcut
    /// </summary>
    public enum RecentShortcutType
    {
        Application = 0,
        Media = 1,
    }

    /// <summary>
    /// A Recent Shortcut information
    /// </summary>
    public class RecentShortcutInfo : ShortcutInfo, IComparable
    {
        /// <summary>
        /// A type for the content of the shortcut
        /// </summary>
        public RecentShortcutType Type { get; set; }

        /// <summary>
        /// An Id for the content of the shortcut
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// A Last used Time
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// A Screenshot image path
        /// </summary>
        public string ScreenshotPath { get; set; }

        /// <summary>
        /// Initialize State of a shortcut.
        /// </summary>
        public override void UpdateState()
        {
            SetCurrentState("default");
        }

        int IComparable.CompareTo(object target)
        {
            var rightShortcutInfo = target as RecentShortcutInfo;
            return Date.CompareTo(rightShortcutInfo.Date) * -1;
        }
    }
}
