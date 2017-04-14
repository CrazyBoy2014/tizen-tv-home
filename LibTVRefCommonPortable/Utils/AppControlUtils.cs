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
using Xamarin.Forms;

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// A class provides App Control utility APIs.
    /// </summary>
    public sealed class AppControlUtils
    {
        /// <summary>
        /// A method makes the package ID's app to be launched.
        /// </summary>
        /// <param name="pkgID">A package ID of the targeted application.</param>
        public static void SendLaunchRequest(string pkgID)
        {
            if (DependencyService.Get<IAppControl>() == null)
            {
                return;
            }

            DependencyService.Get<IAppControl>().SendLaunchRequest(pkgID);
        }

        /// <summary>
        /// A method makes the package ID's app to be launched.
        /// </summary>
        /// <param name="pkgID">A package ID of the targeted application.</param>
        /// <param name="extraData">A extra data for App Control invoking.</param>
        public static void SendLaunchRequest(string pkgID, IDictionary<string, string> extraData)
        {
            if (DependencyService.Get<IAppControl>() == null)
            {
                return;
            }

            DependencyService.Get<IAppControl>().SendLaunchRequest(pkgID, extraData);
        }

        /// <summary>
        /// A method sends a add pin request App Control to TVApps app.
        /// </summary>
        public static void SendAddAppRequestToApps()
        {
            if (DependencyService.Get<IAppControl>() == null)
            {
                return;
            }

            DependencyService.Get<IAppControl>().SendAddAppRequestToApps();
        }

        /// <summary>
        /// A method sends a pin added notification App control to TVHome app.
        /// </summary>
        /// <param name="addedAddID">A app ID of newly added.</param>
        public static void SendAppAddedNotificationToHome(string addedAddID)
        {
            if (DependencyService.Get<IAppControl>() == null)
            {
                return;
            }

            DependencyService.Get<IAppControl>().SendAppAddedNotificationToHome(addedAddID);
        }

        /// <summary>
        /// A method terminates caller application.
        /// </summary>
        public static void SelfTerminate()
        {
            if (DependencyService.Get<IAppLifeControl>() == null)
            {
                return;
            }

            DependencyService.Get<IAppLifeControl>().SelfTerminate();
        }
    }
}
