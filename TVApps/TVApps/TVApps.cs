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
    public class TVAppsEventArgs : EventArgs
    {
        public string arg;
    }

    public class App : Application, IPlatformNotification
    {
        private static EventHandler<TVAppsEventArgs> MenuKeyListener;
        private static EventHandler<TVAppsEventArgs> AppInstalledListener;
        private static EventHandler<TVAppsEventArgs> AppUninstalledListener;
        private static EventHandler<TVAppsEventArgs> PinAppRequestListener;

        public App()
        {
            MainPage = new MainPage();
        }

        protected override void OnStart()
        {

        }

        protected override void OnSleep()
        {

        }

        protected override void OnResume()
        {

        }

        public static void SetMenuKeyListener(EventHandler<TVAppsEventArgs> listener)
        {
            MenuKeyListener += listener;
        }

        public static void SetAppInstalledListener(EventHandler<TVAppsEventArgs> listener)
        {
            AppInstalledListener += listener;
        }

        public static void SetAppUninstalledListener(EventHandler<TVAppsEventArgs> listener)
        {
            AppUninstalledListener += listener;
        }

        public static void SetPinAppRequestListener(EventHandler<TVAppsEventArgs> listener)
        {
            PinAppRequestListener += listener;
        }

        public void OnAppInstalled(string pkgID)
        {
            DebuggingUtils.Dbg("[[[ App Installed ]]] " + pkgID);
            AppInstalledListener.Invoke(this, new TVAppsEventArgs()
            {
                arg = pkgID,
            });
        }

        public void OnAppUninstalled(string pkgID)
        {
            DebuggingUtils.Dbg("[[[ App Uninstalled ]]] " + pkgID);
            AppUninstalledListener.Invoke(this, new TVAppsEventArgs()
            {
                arg = pkgID,
            });
        }

        public void OnPinAppRequestReceived()
        {
            DebuggingUtils.Dbg("[[[ Pin Add Request ]]] ");
            PinAppRequestListener.Invoke(this, new TVAppsEventArgs());
        }

        public void OnAppPinnedNotificationReceived(string appID)
        {
        }

        public void OnHomeKeyPressed()
        {
        }

        public void OnMenuKeyPressed()
        {
            DebuggingUtils.Dbg("[APPS] Menu Key is pressed");
            MenuKeyListener.Invoke(this, new TVAppsEventArgs()
            {
                arg = "",
            });
        }

    }
}
