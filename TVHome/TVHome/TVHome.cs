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
using LibTVRefCommmonPortable.Utils;
using TVHome.Views;
using Xamarin.Forms;
using LibTVRefCommonPortable.Utils;

namespace TVHome
{
    public class TVHomeEventArgs : EventArgs
    {
        public string arg;
    }

    public class App : Application, IPlatformNotification
    {
        private static EventHandler<TVHomeEventArgs> BackKeyListener;
        private static EventHandler<TVHomeEventArgs> AppInstalledListener;
        private static EventHandler<TVHomeEventArgs> AppUninstalledListener;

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

        public static void SetBackKeyListener(EventHandler<TVHomeEventArgs> listener)
        {
            BackKeyListener += listener;
        }

        public static void SetAppInstalledListener(EventHandler<TVHomeEventArgs> listener)
        {
            AppInstalledListener += listener;
        }

        public static void SetAppUninstalledListener(EventHandler<TVHomeEventArgs> listener)
        {
            AppUninstalledListener += listener;
        }

        public void OnBackKeyPressed()
        {
            DebuggingUtils.Dbg("[[[ Back Key ]]] ");
            BackKeyListener.Invoke(this, new TVHomeEventArgs()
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
    }
}
