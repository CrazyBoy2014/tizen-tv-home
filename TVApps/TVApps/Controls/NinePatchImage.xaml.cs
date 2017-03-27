using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TVApps.Controls
{

    /// <summary>
    /// Custom Control for Nine Patch Image
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class NinePatchImage : Image
    {
        public static readonly BindableProperty BorderLeftProperty = BindableProperty.Create("BorderLeft", typeof(int), typeof(NinePatchImage), default(int));
        public static readonly BindableProperty BorderRightProperty = BindableProperty.Create("BorderRight", typeof(int), typeof(NinePatchImage), default(int));
        public static readonly BindableProperty BorderTopProperty = BindableProperty.Create("BorderTop", typeof(int), typeof(NinePatchImage), default(int));
        public static readonly BindableProperty BorderBottomProperty = BindableProperty.Create("BorderBottom", typeof(int), typeof(NinePatchImage), default(int));

        public int BorderLeft
        {
            get { return (int)GetValue(BorderLeftProperty); }
            set { SetValue(BorderLeftProperty, value); }
        }

        public int BorderRight
        {
            get { return (int)GetValue(BorderRightProperty); }
            set { SetValue(BorderRightProperty, value); }
        }

        public int BorderTop
        {
            get { return (int)GetValue(BorderTopProperty); }
            set { SetValue(BorderTopProperty, value); }
        }

        public int BorderBottom
        {
            get { return (int)GetValue(BorderBottomProperty); }
            set { SetValue(BorderBottomProperty, value); }
        }

        public NinePatchImage()
        {
            InitializeComponent();
        }
    }
}
