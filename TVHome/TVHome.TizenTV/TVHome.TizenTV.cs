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
        private Timer timerForKeyGrab;
        private Timer timerForIconified;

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

        private void CallbackForKeyGrab(Object state)
        {
            MainWindow.KeyGrab(ElmSharp.EvasKeyEventArgs.PlatformHomeButtonName, true);
            MainWindow.KeyGrab(ElmSharp.EvasKeyEventArgs.PlatformMenuButtonName, true);
            ElmPort.SetKeyGrabExclusively((IntPtr)(MainWindow), ElmSharp.EvasKeyEventArgs.PlatformHomeButtonName);
            timerForKeyGrab.Dispose();
            timerForKeyGrab = null;
            DebuggingPort.D("KeyGrab finished");
        }

        private void CallbackForIconified(Object state)
        {
            ElmPort.SetIconified((IntPtr)MainWindow, true);
            timerForIconified.Dispose();
            timerForIconified = null;
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            var app = new App();
            notification = app;

            AppResourcePath = DirectoryInfo.Resource;
            AppDataPath = DirectoryInfo.Data;

            DebuggingPort.D("Home application is being loaded...");
            LoadApplication(app);

            PackageManagerPort.RegisterCallbacks(notification);

            MainWindow.KeyUp += KeyUpListener;
            MainWindow.Alpha = true;

            TimerCallback timerDelegate = new TimerCallback(CallbackForKeyGrab);
            timerForKeyGrab = new Timer(timerDelegate, null, 3000, 0);
        }

        private void KeyUpListener(object sender, ElmSharp.EvasKeyEventArgs e)
        {
            DebuggingPort.D("Key Pressed :" + e.KeyName);
            if (e.KeyName.CompareTo(ElmSharp.EvasKeyEventArgs.PlatformHomeButtonName) == 0)
            {
                if (ElmPort.GetIconified((IntPtr)MainWindow) == true)
                {
                    ElmPort.SetIconified((IntPtr)MainWindow, false);
                    MainWindow.Active();
                    notification.OnHomeKeyPressed();
                }
                else
                {
                    notification.OnHomeKeyPressed();
                    TimerCallback timerDelegate = new TimerCallback(CallbackForIconified);
                    timerForIconified = new Timer(timerDelegate, null, 200, 0);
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
            DebuggingPort.D("OnAppControlReceived, " + e.ReceivedAppControl.Operation);
            DebuggingPort.D("ApplicationId = " + e.ReceivedAppControl.ApplicationId);
            DebuggingPort.D("CallerApplicationId = " + e.ReceivedAppControl.CallerApplicationId);

            if (AppControlPort.AppAddedNotifyOperation.CompareTo(e.ReceivedAppControl.Operation) == 0)
            {
                DebuggingPort.D("App Added Notification");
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
            global::Xamarin.Forms.DependencyService.Register<DebuggingPort>();
            global::Xamarin.Forms.DependencyService.Register<DBPort>();
            global::Xamarin.Forms.DependencyService.Register<AppControlPort>();
            global::Xamarin.Forms.DependencyService.Register<PackageManagerPort>();
            global::Xamarin.Forms.DependencyService.Register<WifiModulePort>();
            global::Xamarin.Forms.DependencyService.Register<BTModulePort>();
            global::Xamarin.Forms.DependencyService.Register<FileSystemWatcherPort>();
            global::Xamarin.Forms.DependencyService.Register<ApplicationManagerPort>();
            global::Xamarin.Forms.DependencyService.Register<FileSystemPort>();
            global::Xamarin.Forms.Platform.Tizen.Forms.Init(app);
            app.Run(args);
        }
    }
}
