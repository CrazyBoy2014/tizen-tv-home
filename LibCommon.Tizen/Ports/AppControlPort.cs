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
    /// Handles the AppControl APIs
    /// </summary>
    public class AppControlPort : IAppControl
    {
        /// <summary>
        /// The app ID of TV reference home application
        /// </summary>
        public static string TVHomeAppID = "org.tizen.xahome";

        /// <summary>
        /// The app ID of TV reference apps-tray application
        /// </summary>
        public static string TVAppsAppID = "org.tizen.xaapps";

        /// <summary>
        /// Represents the operation to be performed between TVHome and TVApps
        /// This operation is sent from TVHomes to TVApps
        /// </summary>
        public static string AddAppOperation = "http://xahome.tizen.org/appcontrol/operation/add_app";

        /// <summary>
        /// Represents the operation to be performed between TVHome and TVApps
        /// This operation is sent from TVApps to TVHome
        /// </summary>
        public static string AppAddedNotifyOperation = "http://xahome.tizen.org/appcontrol/operation/app_added";

        public static string KeyAddedAppID = "AddedAppID";

        /// <summary>
        /// Sends the launch request
        /// </summary>
        /// <param name="appId"> The app ID to explicitly launch</param>
        /// <param name="extraData">The extra data for the app control</param>
        /// <param name="fileUri">The file URI to be opened</param>
        public void SendLaunchRequest(string appId, IDictionary<string, string> extraData = null, string fileUri = null)
        {
            try
            {
                AppControl appControl = new AppControl();

                if (appId == null || appId.Length <= 0)
                {
                    DbgPort.E("The AppID is null or blank");
                    return;
                }

                string value;

                appControl.ApplicationId = appId;

                if (extraData != null)
                {
                    foreach (var key in extraData.Keys)
                    {
                        if (extraData.TryGetValue(key, out value))
                        {
                            appControl.ExtraData.Add(key, value);
                        }
                    }
                }

                if (fileUri != null && fileUri.Length != 0)
                {
                    appControl.Uri = fileUri;
                    appControl.LaunchMode = AppControlLaunchMode.Group;
                    appControl.Mime = "video/*";
                    appControl.Operation = AppControlOperations.View;
                }

                AppControl.SendLaunchRequest(appControl);
            }
            catch (InvalidOperationException)
            {
                DbgPort.E("Failed to create AppControl");
            }
        }

        /// <summary>
        /// Sends the 'Add PIN apps' operation to TV Apps
        /// </summary>
        public void SendAddAppRequestToApps()
        {
            try
            {
                AppControl appControl = new AppControl()
                {
                    ApplicationId = TVAppsAppID,
                    Operation = AddAppOperation,
                };
                AppControl.SendLaunchRequest(appControl);
            }
            catch (ArgumentNullException e)
            {
                DbgPort.E(e.StackTrace);
            }
            catch (InvalidOperationException e)
            {
                DbgPort.E(e.StackTrace);
            }
            catch (TimeoutException e)
            {
                DbgPort.E(e.StackTrace);
            }
        }

        /// <summary>
        /// Sends the pinned app ID to TV Home
        /// </summary>
        /// <param name="addedAddID">The app ID to add PIN list int the TV Home</param>
        public void SendAppAddedNotificationToHome(string addedAddID)
        {
            try
            {
                AppControl appControl = new AppControl()
                {
                    ApplicationId = TVHomeAppID,
                    Operation = AppAddedNotifyOperation,
                };
                appControl.ExtraData.Add(KeyAddedAppID, addedAddID);
                AppControl.SendLaunchRequest(appControl);
            }
            catch (ArgumentNullException e)
            {
                DbgPort.E(e.StackTrace);
            }
            catch (InvalidOperationException e)
            {
                DbgPort.E(e.StackTrace);
            }
            catch (TimeoutException e)
            {
                DbgPort.E(e.StackTrace);
            }
        }
    }
}
