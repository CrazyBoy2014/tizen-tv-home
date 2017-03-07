using System;
using Tizen;
using LibTVRefCommonTizen.Ports;

namespace TVHome.TizenTV
{
    class Program : global::Xamarin.Forms.Platform.Tizen.FormsApplication
    {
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

            AppResourcePath = DirectoryInfo.Resource;
            AppDataPath = DirectoryInfo.Data;
            DebuggingPort.D("Home application is being loaded...");
            LoadApplication(new App());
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
