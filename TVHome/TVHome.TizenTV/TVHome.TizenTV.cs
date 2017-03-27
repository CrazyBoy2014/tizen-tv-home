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
using System.Threading;
using LibTVRefCommonPortable.Utils;
using LibTVRefCommonTizen.Ports;
using Tizen.Applications;
using ElmSharp;


namespace TVHome.TizenTV
{
    class Program : global::Xamarin.Forms.Platform.Tizen.FormsApplication
    {
        IPlatformNotification notification;
        WindowPort windowPort;

        public static string AppResourcePath
        {
            get;
            private set;
        }

        public static string AppDataPath
        {
            get;
            private set;
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            var app = new App();
            notification = app;

            AppResourcePath = DirectoryInfo.Resource;
            AppDataPath = DirectoryInfo.Data;

            DbgPort.D("Home application is being loaded...");
            LoadApplication(app);

            PackageManagerPort.RegisterCallbacks(notification);

            MainWindow.KeyUp += KeyUpListener;
            MainWindow.Alpha = true;

            windowPort = new WindowPort();
            windowPort.MainWindow = MainWindow;

            // Grab key events
            MainWindow.KeyGrab(ElmSharp.EvasKeyEventArgs.PlatformHomeButtonName, true);
            MainWindow.KeyGrab(ElmSharp.EvasKeyEventArgs.PlatformMenuButtonName, true);
            windowPort.SetKeyGrabExclusively(ElmSharp.EvasKeyEventArgs.PlatformHomeButtonName);
        }

        private void KeyUpListener(object sender, ElmSharp.EvasKeyEventArgs e)
        {
            DbgPort.D("Key Pressed :" + e.KeyName);
            if (e.KeyName.CompareTo(ElmSharp.EvasKeyEventArgs.PlatformHomeButtonName) == 0)
            {
                if (notification != null)
                {
                    notification.OnHomeKeyPressed();
                }
            }
            else if (e.KeyName.CompareTo(ElmSharp.EvasKeyEventArgs.PlatformMenuButtonName) == 0)
            {
                if (notification != null)
                {
                    notification.OnMenuKeyPressed();
                }
            }
        }

        protected override void OnTerminate()
        {
            base.OnTerminate();

            notification = null;
            PackageManagerPort.DeregisterCallbacks();
            MainWindow.KeyUngrab(ElmSharp.EvasKeyEventArgs.PlatformHomeButtonName);
            MainWindow.KeyUngrab(ElmSharp.EvasKeyEventArgs.PlatformMenuButtonName);
        }

        protected override void OnAppControlReceived(AppControlReceivedEventArgs e)
        {
            DbgPort.D("OnAppControlReceived, " + e.ReceivedAppControl.Operation);
            DbgPort.D("ApplicationId = " + e.ReceivedAppControl.ApplicationId);
            DbgPort.D("CallerApplicationId = " + e.ReceivedAppControl.CallerApplicationId);

            if (AppControlPort.AppAddedNotifyOperation.CompareTo(e.ReceivedAppControl.Operation) == 0)
            {
                DbgPort.D("App Added Notification");
                string pinnedApp;
                if (e.ReceivedAppControl.ExtraData.TryGet(AppControlPort.KeyAddedAppID, out pinnedApp))
                {
                    notification.OnAppPinnedNotificationReceived(pinnedApp);
                }
                else
                {
                    notification.OnAppPinnedNotificationReceived("");
                }
            }
        }

        static void Main(string[] args)
        {
            var app = new Program();

            DbgPort.Prefix = "Home";

            global::Xamarin.Forms.DependencyService.Register<DbgPort>();
            global::Xamarin.Forms.DependencyService.Register<AppControlPort>();
            global::Xamarin.Forms.DependencyService.Register<PackageManagerPort>();
            global::Xamarin.Forms.DependencyService.Register<WifiModulePort>();
            global::Xamarin.Forms.DependencyService.Register<BTModulePort>();
            global::Xamarin.Forms.DependencyService.Register<FileSystemWatcherPort>();
            global::Xamarin.Forms.DependencyService.Register<ApplicationManagerPort>();
            global::Xamarin.Forms.DependencyService.Register<FileSystemPort>();
            global::Xamarin.Forms.DependencyService.Register<WindowPort>();

            global::Xamarin.Forms.Platform.Tizen.Forms.Init(app, true);
            app.Run(args);
        }
    }
}
