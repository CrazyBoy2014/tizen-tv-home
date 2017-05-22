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
using Tizen.Applications;
using Tizen.Xamarin.Forms.Extension.Renderer;

namespace TVApps.TizenTV
{
    /// <summary>
    /// TV Apps application main entry point
    /// </summary>
    public class Program : Xamarin.Forms.Platform.Tizen.FormsApplication, IAppLifeControl
    {
        /// <summary>
        /// The application instance
        /// </summary>
        private static Program instance;

        /// <summary>
        /// An interface for the platform notification
        /// </summary>
        private IPlatformNotification notification;

        /// <summary>
        /// A method will be called when application is created
        /// </summary>
        protected override void OnCreate()
        {
            base.OnCreate();

            FileSystemPort.AppDataStroagePath = DirectoryInfo.Data;
            FileSystemPort.PlatformShareStroagePath = "/opt/usr/home/owner/share/";

            var app = new App(MainWindow.ScreenSize.Width,
                MainWindow.ScreenSize.Height,
                MainWindow.ScreenDpi.X,
                ElmSharp.Elementary.GetScale());
            notification = app;

            DbgPort.D("-----------------------------------");
            DbgPort.D("Apps application is being loaded...");
            DbgPort.D("-----------------------------------");
            LoadApplication(app);

            PackageManagerPort.RegisterCallbacks(notification);
            MainWindow.Alpha = true;
            MainWindow.KeyUp += KeyUpListener;

            MainWindow.KeyGrab(ElmSharp.EvasKeyEventArgs.PlatformMenuButtonName, true);
            MainWindow.KeyGrab("XF86Info", true);
        }

        /// <summary>
        /// A method will be called when application receives KeyUp event
        /// </summary>

        /// <param name="sender">The source of the event</param>
        /// <param name="args">A EvasKey event's argument</param>
        private void KeyUpListener(object sender, ElmSharp.EvasKeyEventArgs args)
        {
            DebuggingUtils.Dbg("[TVApps.TizenTV.cs] Key Pressed :" + args.KeyName);
            if (args.KeyName.CompareTo(ElmSharp.EvasKeyEventArgs.PlatformMenuButtonName) == 0 ||
                args.KeyName.CompareTo("XF86Info") == 0)
            {
                if (notification != null)
                {
                    notification.OnMenuKeyPressed();
                }
            }
        }

        /// <summary>
        /// A method will be called when application is terminated
        /// </summary>
        protected override void OnTerminate()
        {
            base.OnTerminate();

            notification = null;
            PackageManagerPort.UnregisterCallbacks();
            MainWindow.KeyUngrab(ElmSharp.EvasKeyEventArgs.PlatformMenuButtonName);
            MainWindow.KeyUngrab("XF86Info");
        }

        /// <summary>
        /// A method will be called when application receives AppControl
        /// </summary>
        /// <param name="e">AppControl event argument</param>
        protected override void OnAppControlReceived(AppControlReceivedEventArgs e)
        {
            DbgPort.D("OnAppControlReceived, " + e.ReceivedAppControl.Operation);

            if (AppControlPort.AddAppOperation.CompareTo(e.ReceivedAppControl.Operation) == 0)
            {
                DbgPort.D("Add App Request");
                notification.OnPinAppRequestReceived();
            }
        }

        /// <summary>
        /// The entry point for the application
        /// </summary>
        /// <param name="args">A list of command line arguments</param>
        static void Main(string[] args)
        {
            instance = new Program();

            DbgPort.Prefix = "Apps";

            Xamarin.Forms.DependencyService.Register<DbgPort>();
            Xamarin.Forms.DependencyService.Register<Program>();
            Xamarin.Forms.DependencyService.Register<AppControlPort>();
            Xamarin.Forms.DependencyService.Register<PackageManagerPort>();
            Xamarin.Forms.DependencyService.Register<FileSystemWatcherPort>();
            Xamarin.Forms.DependencyService.Register<ApplicationManagerPort>();
            Xamarin.Forms.DependencyService.Register<FileSystemPort>();
            Xamarin.Forms.DependencyService.Register<SystemSettingsPort>();

            Xamarin.Forms.Platform.Tizen.Forms.Init(instance);
            TizenFormsExtension.Init();

            instance.Run(args);
        }

        /// <summary>
        /// A method terminates application
        /// </summary>
        public void SelfTerminate()
        {
            instance.Exit();
        }
    }
}
