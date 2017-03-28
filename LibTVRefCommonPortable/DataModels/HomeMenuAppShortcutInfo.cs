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
    /// A Home Menu AppShortcut information
    /// </summary>
    /// <seealso cref="ShortcutInfo"/>
    public class HomeMenuAppShortcutInfo : ShortcutInfo
    {
        /// <summary>
        /// A Shortcut status
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// A methods initialize a status of a Shortcut.
        /// </summary>
        public override void UpdateState()
        {
            SetCurrentState("default");
        }

        /// <summary>
        /// A methods changes current status of a Shortcut.
        /// </summary>
        /// <param name="status">A new status</param>
        public void ChangeStatus(string status)
        {
            Status = status;
            OnPropertyChanged("Status");
            SetCurrentState(status);
        }
    }
}
