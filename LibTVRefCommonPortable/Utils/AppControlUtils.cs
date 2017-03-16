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

using Xamarin.Forms;

namespace LibTVRefCommonPortable.Utils
{
    public sealed class AppControlUtils
    {
        public static void SendLaunchRequest(string PkgID)
        {
            if (DependencyService.Get<IAppControl>() == null)
            {
                return;
            }

            DependencyService.Get<IAppControl>().SendLaunchRequest(PkgID);
        }

        public static void SendAddAppRequestToApps()
        {
            if (DependencyService.Get<IAppControl>() == null)
            {
                return;
            }

            DependencyService.Get<IAppControl>().SendAddAppRequestToApps();
        }

        public static void SendAppAddedNotificationToHome(string addedAddID)
        {
            if (DependencyService.Get<IAppControl>() == null)
            {
                return;
            }

            DependencyService.Get<IAppControl>().SendAppAddedNotificationToHome(addedAddID);
        }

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
