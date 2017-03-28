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
    /// A class defines App Control behavior.
    /// </summary>
    public class AppControlAction : IAction
    {
        /// <summary>
        /// A target application ID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// A method which invoke a App Control to the application of the AppID
        /// </summary>
        /// <returns>a next state after App Control invocation</returns>
        public string Execute()
        {
            string result = "default";
            AppControlUtils.SendLaunchRequest(AppID);

            return result;
        }
    }
}
