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


namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// An interface for the platform notification.
    /// </summary>
    public interface IPlatformNotification
    {
        /// <summary>
        /// A method will be called when the Home remote control key is pressed.
        /// </summary>
        void OnHomeKeyPressed();

        /// <summary>
        /// A method will be called when the Menu remote control key is pressed.
        /// </summary>
        void OnMenuKeyPressed();

        /// <summary>
        /// A method will be called if an app is installed.
        /// </summary>
        /// <param name="pkgID">A package ID of newly installed.</param>
        void OnAppInstalled(string pkgID);

        /// <summary>
        /// A method will be called if an app is uninstalled.
        /// </summary>
        /// <param name="pkgID">A package ID of uninstalled.</param>
        void OnAppUninstalled(string pkgID);

        /// <summary>
        /// A method will be called if the app gets a App Control request for pinning a app.
        /// </summary>
        void OnPinAppRequestReceived();

        /// <summary>
        /// A method will be called if the app gets an app pinned notification App Control request.
        /// </summary>
        /// <param name="appID">A pinned app ID</param>
        void OnAppPinnedNotificationReceived(string appID);

        /// <summary>
        /// A method will be called when the Navigation remote control key is pressed.
        /// </summary>
        /// <param name="keyName">A pressed remote control key name</param>
        void OnNavigationKeyPressed(string keyName);
    }
}
