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

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// A interface for App Control feature
    /// </summary>
    public interface IAppControl
    {
        /// <summary>
        /// A method makes the package ID's app to be launched.
        /// </summary>
        /// <param name="pkgID">A package ID of the targeted application.</param>
        void SendLaunchRequest(string pkgID);

        /// <summary>
        /// Sends the launch request
        /// </summary>
        /// <param name="AppId"> The app ID to explicitly launch</param>
        /// <param name="extraData">The extra data for the app control</param>
        void SendLaunchRequest(string AppId, IDictionary<string, string> extraData);

        /// <summary>
        /// A method sends a add pin request App Control to TVApps app.
        /// </summary>
        void SendAddAppRequestToApps();

        /// <summary>
        /// A method sends a pin added notification App control to TVHome app.
        /// </summary>
        /// <param name="addedAddID">A app ID of newly added.</param>
        void SendAppAddedNotificationToHome(string addedAddID);
    }
}
