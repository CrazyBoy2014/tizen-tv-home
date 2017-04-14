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
using Tizen.Applications;
using System.Collections.Generic;

namespace LibTVRefCommonTizen.Ports
{
    /// <summary>
    /// Handles the Appcontrol APIs
    /// </summary>
    public class AppControlPort : IAppControl
    {
        /// <summary>
        /// The app ID of TV reference home application
        /// </summary>
        // TODO : change application later
        public static string TVHomeAppID = "org.tizen.xahome";

        /// <summary>
        /// The app ID of TV reference apps-tray application
        /// </summary>
        public static string TVAppsAppID = "org.tizen.xaapps";

        /// <summary>
        /// Represents the operation to be performed between TVHome and TVApps
        /// This operation is sended from TVHomes to TVApps
        /// </summary>
        public static string AddAppOperation = "http://xahome.tizen.org/appcontrol/operation/add_app";

        /// <summary>
        /// Represents the operation to be performed between TVHome and TVApps
        /// This operation is sended from TVApps to TVHome
        /// </summary>
        public static string AppAddedNotifyOperation = "http://xahome.tizen.org/appcontrol/operation/app_added";

        public static string KeyAddedAppID = "AddedAppID";

        /// <summary>
        /// Sends the launch request
        /// </summary>
        /// <param name="AppId"> The app ID to explicitly launch</param>
        public void SendLaunchRequest(string AppId)
        {
            try
            {
                AppControl appControl = new AppControl();

                if (AppId == null || AppId.Length <= 0)
                {
                    DebuggingUtils.Err("The AppID is null or blank");
                    return;
                }

                appControl.ApplicationId = AppId;

                AppControl.SendLaunchRequest(appControl);
            }
            catch (InvalidOperationException)
            {
                DebuggingUtils.Err("Failed to create AppControl");
            }
        }

        /// <summary>
        /// Sends the launch request
        /// </summary>
        /// <param name="AppId"> The app ID to explicitly launch</param>
        /// <param name="extraData">The extra data for the app control</param>
        public void SendLaunchRequest(string AppId, IDictionary<string, string> extraData)
        {
            try
            {
                AppControl appControl = new AppControl();

                if (AppId == null || AppId.Length <= 0)
                {
                    DebuggingUtils.Err("The AppID is null or blank");
                    return;
                }

                string value;

                appControl.ApplicationId = AppId;
                foreach (var key in extraData.Keys)
                {
                    if (extraData.TryGetValue(key, out value))
                    {
                        appControl.ExtraData.Add(key, value);
                    }
                }

                AppControl.SendLaunchRequest(appControl);
            }
            catch (InvalidOperationException)
            {
                DebuggingUtils.Err("Failed to create AppControl");
            }
        }

        /// <summary>
        /// Sends the 'Add PIN apps' operation to TV Apps
        /// </summary>
        public void SendAddAppRequestToApps()
        {
            AppControl appControl = new AppControl()
            {
                ApplicationId = TVAppsAppID,
                Operation = AddAppOperation,
            };
            AppControl.SendLaunchRequest(appControl);
        }

        /// <summary>
        /// Sends the pinned app ID to TV Home
        /// </summary>
        /// <param name="addedAddID">The app ID to add PIN list int the TV Home</param>
        public void SendAppAddedNotificationToHome(string addedAddID)
        {
            AppControl appControl = new AppControl()
            {
                ApplicationId = TVHomeAppID,
                Operation = AppAddedNotifyOperation,
            };
            appControl.ExtraData.Add(KeyAddedAppID, addedAddID);
            AppControl.SendLaunchRequest(appControl);
        }
    }
}
