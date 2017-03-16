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

namespace LibTVRefCommonTizen.Ports
{
    public class AppControlPort : IAppControl
    {
        // TODO : change application later
        public static string TVHomeAppID = "org.tizen.example.TVHome.TizenTV";
        public static string TVAppsAppID = "org.tizen.example.TVApps.TizenTV";

        public static string AddAppOperation = "http://xahome.tizen.org/appcontrol/operation/add_app";
        public static string AppAddedNotifyOperation = "http://xahome.tizen.org/appcontrol/operation/app_added";

        public static string KeyAddedAppID = "AddedAppID";

        public void SendLaunchRequest(string PkgID)
        {
            AppControl appControl = new AppControl();

            if (PkgID != null)
            {
                appControl.ApplicationId = PkgID;
            }
            else
            {
                appControl.ApplicationId = "org.tizen.settings";
            }

            AppControl.SendLaunchRequest(appControl);
        }

        public void SendAddAppRequestToApps()
        {
            AppControl appControl = new AppControl()
            {
                ApplicationId = TVAppsAppID,
                Operation = AddAppOperation,
            };
            AppControl.SendLaunchRequest(appControl);
        }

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
