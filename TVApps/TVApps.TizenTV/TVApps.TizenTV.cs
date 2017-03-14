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

namespace TVApps.TizenTV
{
    public class Program : Xamarin.Forms.Platform.Tizen.FormsApplication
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

            DebuggingPort.D("Apps application is being loaded...");
            LoadApplication(app);

            PackageManagerPort.RegisterCallbacks(notification);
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
            MainWindow.KeyUngrab(ElmSharp.EvasKeyEventArgs.PlatformBackButtonName);
            MainWindow.KeyUp -= KeyUpListener;
        }

        static void Main(string[] args)
        {
            var app = new Program();

            Xamarin.Forms.DependencyService.Register<DebuggingPort>();
            Xamarin.Forms.DependencyService.Register<DBPort>();
            Xamarin.Forms.DependencyService.Register<AppControlPort>();
            Xamarin.Forms.DependencyService.Register<PackageManagerPort>();
            Xamarin.Forms.DependencyService.Register<WifiModulePort>();
            Xamarin.Forms.DependencyService.Register<BTModulePort>();
            Xamarin.Forms.DependencyService.Register<FileSystemWatcherPort>();
            Xamarin.Forms.DependencyService.Register<ApplicationManagerPort>();
            Xamarin.Forms.DependencyService.Register<FileSystemPort>();
            // TODO : add true argument at end.
            Xamarin.Forms.Platform.Tizen.Forms.Init(app);

            app.Run(args);

        }

    }
}
