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
using TVHome.Views;
using Xamarin.Forms;

namespace TVHome
{
    /// <summary>
    /// A custom EventArgs with string field
    /// </summary>
    public class TVHomeEventArgs : EventArgs
    {
        public string arg;
    }

    /// <summary>
    /// A TVHomeStatus type enumeration
    /// </summary>
    public enum TVHomeStatus
    {
        OnStart,
        OnSleep,
        OnResume,
    }

    /// <summary>
    /// A class that represents TV Home application
    /// </summary>
    public class App : Application, IPlatformNotification
    {
        /// <summary>
        /// A keyword for checking app status
        /// </summary>
        public static readonly string AppStatus = "appstatus";

        /// <summary>
        /// An event handler for handling Home key pressed event
        /// </summary>
        private static EventHandler<TVHomeEventArgs> HomeKeyListener;

        /// <summary>
        /// An event handler for handling Menu key pressed event
        /// </summary>
        private static EventHandler<TVHomeEventArgs> MenuKeyListener;

        /// <summary>
        /// An event handler for handling application installed event
        /// </summary>
        private static EventHandler<TVHomeEventArgs> AppInstalledListener;

        /// <summary>
        /// An event handler for handling application uninstalled event
        /// </summary>
        private static EventHandler<TVHomeEventArgs> AppUninstalledListener;

        /// <summary>
        /// An event handler for handling application pinned event
        /// </summary>
        private static EventHandler<TVHomeEventArgs> AppPinnedNotificationListener;

        /// <summary>
        /// A Constructor
        /// Sets main page to MainPage instance
        /// </summary>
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
        /// A method is called when the application starts
        /// </summary>
        protected override void OnStart()
        {
            MessagingCenter.Send<App, TVHomeStatus>(this, "appstatus", TVHomeStatus.OnStart);
        }

        /// <summary>
        /// A method is called when the application enters the sleeping state
        /// </summary>
        protected override void OnSleep()
        {
            MessagingCenter.Send<App, TVHomeStatus>(this, "appstatus", TVHomeStatus.OnSleep);
        }

        /// <summary>
        /// A method is called when the application resumes from a sleeping state
        /// </summary>
        protected override void OnResume()
        {
            MessagingCenter.Send<App, TVHomeStatus>(this, "appstatus", TVHomeStatus.OnResume);
        }

        /// <summary>
        /// A method adds EventHandler to HomeKeyListener
        /// </summary>
        /// <param name="listener">The EventHandler for adding</param>
        public static void SetHomeKeyListener(EventHandler<TVHomeEventArgs> listener)
        {
            HomeKeyListener += listener;
        }

        /// <summary>
        /// A method adds EventHandler to MenuKeyListener
        /// </summary>
        /// <param name="listener">The EventHandler for adding</param>
        public static void SetMenuKeyListener(EventHandler<TVHomeEventArgs> listener)
        {
            MenuKeyListener += listener;
        }

        /// <summary>
        /// A method adds EventHandler to AppInstalledListener
        /// </summary>
        /// <param name="listener">The EventHandler for adding</param>
        public static void SetAppInstalledListener(EventHandler<TVHomeEventArgs> listener)
        {
            AppInstalledListener += listener;
        }

        /// <summary>
        /// A method adds EventHandler to AppUninstalledListener
        /// </summary>
        /// <param name="listener">The EventHandler for adding</param>
        public static void SetAppUninstalledListener(EventHandler<TVHomeEventArgs> listener)
        {
            AppUninstalledListener += listener;
        }

        /// <summary>
        /// A method adds EventHandler to AppPinnedNotificationListener
        /// </summary>
        /// <param name="listener">The EventHandler for adding</param>
        public static void SetAppPinnedNotificationListener(EventHandler<TVHomeEventArgs> listener)
        {
            AppPinnedNotificationListener += listener;
        }

        /// <summary>
        /// A method for handling home key pressed event
        /// </summary>
        public void OnHomeKeyPressed()
        {
            DebuggingUtils.Dbg("[[[ Home Key ]]] ");
            HomeKeyListener?.Invoke(this, new TVHomeEventArgs()
            {
                arg = "",
            });
        }

        /// <summary>
        /// A method for handling menu key pressed event
        /// </summary>
        public void OnMenuKeyPressed()
        {
            DebuggingUtils.Dbg("\" Menu Key \" ");
            MenuKeyListener?.Invoke(this, new TVHomeEventArgs()
            {
                arg = "",
            });
        }

        public void OnNavigationKeyPressed(string keyName)
        {
            DebuggingUtils.Dbg("OnNavigationKeyPressed, " + keyName);
            MessagingCenter.Send<App, string>(this, "NavigationKeyPressed", keyName);
        }

        /// <summary>
        /// A method for handling application installed event
        /// </summary>
        /// <param name="pkgID">An installed package ID</param>
        public void OnAppInstalled(string pkgID)
        {
            DebuggingUtils.Dbg("[[[ App Installed ]]] " + pkgID);
            AppInstalledListener?.Invoke(this, new TVHomeEventArgs()
            {
                arg = pkgID,
            });
        }

        /// <summary>
        /// A method for handling application uninstalled event
        /// </summary>
        /// <param name="pkgID">A uninstalled package ID</param>
        public void OnAppUninstalled(string pkgID)
        {
            DebuggingUtils.Dbg("[[[ App Uninstalled ]]] " + pkgID);
            AppUninstalledListener?.Invoke(this, new TVHomeEventArgs()
            {
                arg = pkgID,
            });
        }

        /// <summary>
        /// A method for receiving a pin app App Control request
        /// </summary>
        public void OnPinAppRequestReceived()
        {

        }

        /// <summary>
        /// A method for receiving application pinned notification and invoke pinned event
        /// </summary>
        /// <param name="appID">A pinned app ID</param>
        public void OnAppPinnedNotificationReceived(String appID)
        {
            DebuggingUtils.Dbg("[[[ App Pinned ]]] " + appID);
            AppPinnedNotificationListener?.Invoke(this, new TVHomeEventArgs()
            {
                arg = appID,
            });
        }
    }
}
