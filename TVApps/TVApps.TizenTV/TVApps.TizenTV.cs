using System;
using TVApps;

namespace TVApps.TizenTV
{
    class Program : Xamarin.Forms.Platform.Tizen.FormsApplication
    {
        protected override void OnCreate()
        {
            base.OnCreate();
            Xamarin.Forms.DependencyService.Register<SystemMessagingPort>();
            LoadApplication(new App());
        }

        static void Main(string[] args)
        {
            var app = new Program();
            Xamarin.Forms.Platform.Tizen.Forms.Init(app);
            app.Run(args);
        }
    }
}
