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
using TVApps.Views;
using LibTVRefCommonPortable.Utils;
using System;

namespace TVApps
{
    /// <summary>
    /// A custom EventArgs with string field
    /// </summary>
    public class TVAppsEventArgs : EventArgs
    {
        public string arg;
    }

    /// <summary>
    /// A class that represents TV Apps application.
    /// </summary>
    public class App : Application, IPlatformNotification
    {
        /// <summary>
        /// An event handler for handling MenuKey event
        /// </summary>
        private static EventHandler<TVAppsEventArgs> MenuKeyListener;

        /// <summary>
        /// An event handler for handling AppInstalled event
        /// </summary>
        private static EventHandler<TVAppsEventArgs> AppInstalledListener;

        /// <summary>
        /// An event handler for handling AppUninstalled event
        /// </summary>
        private static EventHandler<TVAppsEventArgs> AppUninstalledListener;

        /// <summary>
        /// An event handler for handling PinApp request for TV Home
        /// </summary>
        private static EventHandler<TVAppsEventArgs> PinAppRequestListener;


        /// <summary>
        /// A constructor
        /// Sets main page to MainPage instance
        /// </summary>
        /// <see cref="MainPage"/>
        /// <param name="screenWidth">Screen Width</param>
        /// <param name="screenHeight">Screen Height</param>
        /// <param name="dpi">Screen DPI</param>
        /// <param name="scaleRatio">Scale ratio</param>
        public App(int screenWidth, int screenHeight, int dpi, double scaleRatio)
        {
            SizeUtils.ScreenWidth = screenWidth;
            SizeUtils.ScreenHeight = screenHeight;
            SizeUtils.Dpi = dpi;
            SizeUtils.ScaleRatio = scaleRatio;

            try
            {
                string modelName;
                if (DependencyService.Get<ISystemSettings>() != null && DependencyService.Get<ISystemSettings>().GetSystemModelName(out modelName))
                {
                    SizeUtils.SetModelName(modelName);
                }
            }
            catch (Exception e)
            {
                DebuggingUtils.Err("Cant get model name!!!, " + e.Message);
            }

            MainPage = new MainPage();
        }

        /// <summary>
        /// This method is called when the application starts
        /// </summary>
        protected override void OnStart()
        {

        }

        /// <summary>
        /// This method is called when the application enters the sleeping state
        /// </summary>
        protected override void OnSleep()
        {

        }

        /// <summary>
        /// This method is called when the application resumes from a sleeping state
        /// </summary>
        protected override void OnResume()
        {

        }

        /// <summary>
        /// A method adds EventHandler to MenuKeyListener
        /// </summary>
        /// <param name="listener">The EventHandler for adding</param>
        public static void SetMenuKeyListener(EventHandler<TVAppsEventArgs> listener)
        {
            MenuKeyListener += listener;
        }

        /// <summary>
        /// A method adds EventHandler to AppInstalledListener
        /// </summary>
        /// <param name="listener">The EventHandler for adding</param>
        public static void SetAppInstalledListener(EventHandler<TVAppsEventArgs> listener)
        {
            AppInstalledListener += listener;
        }

        /// <summary>
        /// A method adds EventHandler to AppUninstalledListener
        /// </summary>
        /// <param name="listener">The EventHandler for adding</param>
        public static void SetAppUninstalledListener(EventHandler<TVAppsEventArgs> listener)
        {
            AppUninstalledListener += listener;
        }

        /// <summary>
        /// A method adds EventHandler to PinAppRequestListener
        /// </summary>
        /// <param name="listener">The EventHandler for adding</param>
        public static void SetPinAppRequestListener(EventHandler<TVAppsEventArgs> listener)
        {
            PinAppRequestListener += listener;
        }

        /// <summary>
        /// A method will be called if an app is installed.
        /// </summary>
        /// <param name="pkgID">A package ID of newly installed.</param>
        public void OnAppInstalled(string pkgID)
        {
            DebuggingUtils.Dbg("[[[ App Installed ]]] " + pkgID);
            AppInstalledListener.Invoke(this, new TVAppsEventArgs()
            {
                arg = pkgID,
            });
        }

        /// <summary>
        /// A method will be called if an app is uninstalled.
        /// </summary>
        /// <param name="pkgID">A package ID of uninstalled.</param>
        public void OnAppUninstalled(string pkgID)
        {
            DebuggingUtils.Dbg("[[[ App Uninstalled ]]] " + pkgID);
            AppUninstalledListener.Invoke(this, new TVAppsEventArgs()
            {
                arg = pkgID,
            });
        }

        /// <summary>
        /// A method will be called if the app gets a pin app App Control request.
        /// </summary>
        public void OnPinAppRequestReceived()
        {
            DebuggingUtils.Dbg("[[[ Pin Add Request ]]] ");
            PinAppRequestListener.Invoke(this, new TVAppsEventArgs());
        }

        /// <summary>
        /// A method will be called if the app gets an app pinned notification App Control request.
        /// </summary>
        /// <param name="appID">A pinned app ID</param>/// <summary>
        public void OnAppPinnedNotificationReceived(string appID)
        {
        }

        /// <summary>
        /// A method will be called when the Home remote control key is pressed.
        /// </summary>
        public void OnHomeKeyPressed()
        {
        }

        /// <summary>
        /// A method will be called when the Menu remote control key is pressed.
        /// </summary>
        public void OnMenuKeyPressed()
        {
            DebuggingUtils.Dbg("[APPS] Menu Key is pressed");
            MenuKeyListener.Invoke(this, new TVAppsEventArgs()
            {
                arg = "",
            });
        }

        /// <summary>
        /// A method will be called when the Navigation remote control key is pressed.
        /// </summary>
        /// <param name="keyName">A pressed remote control key name</param>
        public void OnNavigationKeyPressed(string keyName)
        {

        }
    }
}
