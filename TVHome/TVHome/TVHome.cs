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
    public class TVHomeEventArgs : EventArgs
    {
        public string arg;
    }

    public enum TVHomeStatus
    {
        OnStart,
        OnSleep,
        OnResume,
    }

    public class App : Application, IPlatformNotification
    {
        public static readonly string AppStatus = "appstatus";

        private static EventHandler<TVHomeEventArgs> HomeKeyListener;
        private static EventHandler<TVHomeEventArgs> MenuKeyListener;
        private static EventHandler<TVHomeEventArgs> AppInstalledListener;
        private static EventHandler<TVHomeEventArgs> AppUninstalledListener;
        private static EventHandler<TVHomeEventArgs> AppPinnedNotificationListener;

        public App()
        {
            MainPage = new MainPage();
        }

        protected override void OnStart()
        {
            MessagingCenter.Send<App, TVHomeStatus>(this, "appstatus", TVHomeStatus.OnStart);
        }

        protected override void OnSleep()
        {
            MessagingCenter.Send<App, TVHomeStatus>(this, "appstatus", TVHomeStatus.OnSleep);
        }

        protected override void OnResume()
        {
            MessagingCenter.Send<App, TVHomeStatus>(this, "appstatus", TVHomeStatus.OnResume);
        }

        public static void SetHomeKeyListener(EventHandler<TVHomeEventArgs> listener)
        {
            HomeKeyListener += listener;
        }

        public static void SetMenuKeyListener(EventHandler<TVHomeEventArgs> listener)
        {
            MenuKeyListener += listener;
        }

        public static void SetAppInstalledListener(EventHandler<TVHomeEventArgs> listener)
        {
            AppInstalledListener += listener;
        }

        public static void SetAppUninstalledListener(EventHandler<TVHomeEventArgs> listener)
        {
            AppUninstalledListener += listener;
        }
        
        public static void SetAppPinnedNotificationListener(EventHandler<TVHomeEventArgs> listener)
        {
            AppPinnedNotificationListener += listener;
        }

        public void OnHomeKeyPressed()
        {
            DebuggingUtils.Dbg("[[[ Home Key ]]] ");
            HomeKeyListener.Invoke(this, new TVHomeEventArgs()
            {
                arg = "",
            });
        }

        public void OnMenuKeyPressed()
        {
            DebuggingUtils.Dbg("\" Menu Key \" ");
            MenuKeyListener.Invoke(this, new TVHomeEventArgs()
            {
                arg = "",
            });
        }

        public void OnAppInstalled(string pkgID)
        {
            DebuggingUtils.Dbg("[[[ App Installed ]]] " + pkgID);
            AppInstalledListener.Invoke(this, new TVHomeEventArgs()
            {
                arg = pkgID,
            });
        }

        public void OnAppUninstalled(string pkgID)
        {
            DebuggingUtils.Dbg("[[[ App Uninstalled ]]] " + pkgID);
            AppUninstalledListener.Invoke(this, new TVHomeEventArgs()
            {
                arg = pkgID,
            });
        }

        public void OnPinAppRequestReceived()
        {

        }

        public void OnAppPinnedNotificationReceived(String AppID)
        {
            DebuggingUtils.Dbg("[[[ App Pinned ]]] " + AppID);
            AppPinnedNotificationListener.Invoke(this, new TVHomeEventArgs()
            {
                arg = AppID,
            });
        }
    }
}
