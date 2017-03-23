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
using LibTVRefCommonTizen.Ports;
using Tizen.Applications;
using System.Threading;

namespace TVApps.TizenTV
{
    public class Program : Xamarin.Forms.Platform.Tizen.FormsApplication, IAppLifeControl
    {
        private static Program instance;
        private IPlatformNotification notification;
        private Timer timerForKeyGrab;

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
            MainWindow.KeyGrab(ElmSharp.EvasKeyEventArgs.PlatformMenuButtonName, true);
            timerForKeyGrab.Dispose();
            timerForKeyGrab = null;
            DebuggingUtils.Dbg("KeyGrab finished");
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            var app = new App();
            notification = app;

            AppResourcePath = DirectoryInfo.Resource;
            AppDataPath = DirectoryInfo.Data;

            DebuggingPort.D("Apps application is being loaded...");
            LoadApplication(app);

            PackageManagerPort.RegisterCallbacks(notification);

            MainWindow.KeyUp += KeyUpListener;

            TimerCallback timerDelegate = new TimerCallback(CallbackForKeyGrab);
            timerForKeyGrab = new Timer(timerDelegate, MainWindow, 3000, 0);
        }

        private void KeyUpListener(object sender, ElmSharp.EvasKeyEventArgs e)
        {
            DebuggingUtils.Dbg("[TVApps.TizenTV.cs] Key Pressed :" + e.KeyName);
            if (e.KeyName.CompareTo(ElmSharp.EvasKeyEventArgs.PlatformMenuButtonName) == 0)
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
            MainWindow.KeyUngrab(ElmSharp.EvasKeyEventArgs.PlatformBackButtonName);
            MainWindow.KeyUngrab(ElmSharp.EvasKeyEventArgs.PlatformMenuButtonName);

        }

        protected override void OnAppControlReceived(AppControlReceivedEventArgs e)
        {
            DebuggingPort.D("OnAppControlReceived, " + e.ReceivedAppControl.Operation);

            if (AppControlPort.AddAppOperation.CompareTo(e.ReceivedAppControl.Operation) == 0)
            {
                DebuggingPort.D("Add App Request");
                notification.OnPinAppRequestReceived();
            }
        }

        static void Main(string[] args)
        {
            instance = new Program();

            Xamarin.Forms.DependencyService.Register<DebuggingPort>();
            Xamarin.Forms.DependencyService.Register<DBPort>();
            Xamarin.Forms.DependencyService.Register<Program>();
            Xamarin.Forms.DependencyService.Register<AppControlPort>();
            Xamarin.Forms.DependencyService.Register<PackageManagerPort>();
            Xamarin.Forms.DependencyService.Register<WifiModulePort>();
            Xamarin.Forms.DependencyService.Register<BTModulePort>();
            Xamarin.Forms.DependencyService.Register<FileSystemWatcherPort>();
            Xamarin.Forms.DependencyService.Register<ApplicationManagerPort>();
            Xamarin.Forms.DependencyService.Register<FileSystemPort>();
            // TODO : add true argument at end.
            Xamarin.Forms.Platform.Tizen.Forms.Init(instance);

            instance.Run(args);

        }

        public void SelfTerminate()
        {
            instance.Exit();
        }
    }
}
