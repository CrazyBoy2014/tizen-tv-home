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

using LibTVRefCommonPortable.Utils;
using LibTVRefCommonTizen.Ports;

namespace TVHome.TizenTV
{
    class Program : global::Xamarin.Forms.Platform.Tizen.FormsApplication
    {
        IPlatformNotification notification;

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

            DebuggingPort.D("Home application is being loaded...");
            LoadApplication(app);

            PackageManagerPort.RegisterCallbacks(notification);
            MainWindow.KeyGrab(ElmSharp.EvasKeyEventArgs.PlatformHomeButtonName, true);
            MainWindow.KeyUp += KeyUpListener;
        }

        private void KeyUpListener(object sender, ElmSharp.EvasKeyEventArgs e)
        {
            if (e.KeyName.CompareTo(ElmSharp.EvasKeyEventArgs.PlatformBackButtonName) == 0)
            {
                if (notification != null)
                {
                    notification.OnBackKeyPressed();
                }
            }
        }

        protected override void OnTerminate()
        {
            base.OnTerminate();

            notification = null;
            PackageManagerPort.DeregisterCallbacks();
            MainWindow.KeyUngrab(ElmSharp.EvasKeyEventArgs.PlatformHomeButtonName);
            MainWindow.KeyUp -= KeyUpListener;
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
