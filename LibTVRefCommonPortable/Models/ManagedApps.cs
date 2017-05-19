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

namespace LibTVRefCommonPortable.Models
{
    /// <summary>
    /// A class has some apps have to managed in the TVHome, TVApps by platform policy reason.
    /// </summary>
    public class ManagedApps
    {
        /// <summary>
        /// The app ID of TV reference home application
        /// </summary>
        // TODO : change application later
        public static string TVHomeAppID
        {
            get
            {
                return "org.tizen.xahome";
            }
        }

        /// <summary>
        /// The app ID of TV reference apps-tray application
        /// </summary>
        public static string TVAppsAppID
        {
            get
            {
                return "org.tizen.xaapps";
            }
        }

        /// <summary>
        /// The app ID of TV reference apps-tray application
        /// </summary>
        public static string MediaHubAppID
        {
            get
            {
                return "org.tizen.xamediahub";
            }
        }

        /// <summary>
        /// The Settings App ID
        /// </summary>
        public static string SettingsAppID
        {
            get
            {
                return "org.tizen.settings";
            }
        }

        /// <summary>
        /// Checks application isn't pinnable
        /// </summary>
        /// <param name="appID">Application id for checking</param>
        /// <returns>If the application isn't pinnable return 'true'</returns>
        public static bool IsNonPinnableApps(string appID)
        {
            if (appID.CompareTo(TVHomeAppID) == 0 ||
                  appID.CompareTo(TVAppsAppID) == 0 ||
                  appID.CompareTo(MediaHubAppID) == 0 ||
                  appID.CompareTo(SettingsAppID) == 0)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Checks application have to be hidden at recently used application
        /// </summary>
        /// <param name="appID">Application id for checking</param>
        /// <returns>If the application have to be hidden, return 'true'</returns>
        public static bool IsHiddenRecentApp(string appID)
        {
            if (appID.CompareTo(TVHomeAppID) == 0 ||
                  appID.CompareTo(TVAppsAppID) == 0 ||
                  appID.CompareTo(MediaHubAppID) == 0 ||
                  appID.CompareTo(SettingsAppID) == 0)
            {
                return true;
            }

            // TODO : remove this, only for TDC
            if (appID.Contains("etflix") ||
                  appID.StartsWith("org.volt") ||
                    appID.StartsWith("org.tizen.emanual"))
            {
                return true;
            }

            return false;
        }
    }
}
