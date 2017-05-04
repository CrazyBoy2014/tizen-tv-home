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
using LibTVRefCommonPortable.Utils;

namespace LibTVRefCommonPortable.DataModels
{
    /// <summary>
    /// A Media ControlAction.
    /// </summary>
    class MediaControlAction : AppControlAction
    {
        /// <summary>
        /// A file URI to be open
        /// </summary>
        public string FileUri { get; set; }

        /// <summary>
        /// A method execute a action.
        /// </summary>
        /// <returns>A next statue of a Shortcut.</returns>
        new public string Execute()
        {
            // Warn : Do NOT pass 'E'xtraData, it will create a new Dictionary and it might cause unexpected situation.
            AppControlUtils.SendLaunchRequest(AppID, extraData, FileUri);
            return "default";
        }
    }
}
