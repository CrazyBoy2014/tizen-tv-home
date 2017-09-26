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
using System.Windows.Input;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.TizenSpecific;

namespace TVApps.Views
{
    /// <summary>
    /// A custom view for displaying footer when CurrentStatus of MainPage is AppsStatus.Pin
    /// </summary>
    public partial class FooterPinStatus : RelativeLayout
    {
        /// <summary>
        /// The Done button object
        /// </summary>
        public Button DoneButton { private set; get; }

        /// <summary>
        /// A Container for additional information labels
        /// </summary>
        public StackLayout additionalInfo;

        /// <summary>
        /// A label for displaying pinned or unpinned application name
        /// </summary>
        private Xamarin.Forms.Label AppNameLabel;

        /// <summary>
        /// A label for displaying pin or unpin information
        /// </summary>
        private Xamarin.Forms.Label AfterLabel;

        /// <summary>
        /// Counts of pinned applications
        /// </summary>
        private static int pinnedAppCount = 0;

        /// <summary>
        /// Identifies the SumOfCheckedApp bindable property
        /// </summary>
        public static readonly BindableProperty SumOfCheckedAppProperty = BindableProperty.Create("SumOfCheckedApp", typeof(int), typeof(FooterPinStatus), default(int));

        /// <summary>
        /// Gets or sets count of checked AppItemCell
        /// </summary>
        public int SumOfCheckedApp
        {
            get { return (int)GetValue(SumOfCheckedAppProperty); }
            set { SetValue(SumOfCheckedAppProperty, value); }
        }

        /// <summary>
        /// Identifies the PinnedAppName bindable property
        /// </summary>
        public static readonly BindableProperty PinnedAppNameProperty = BindableProperty.Create("PinnedAppName", typeof(string), typeof(FooterPinStatus), null);

        /// <summary>
        /// Gets or sets name of pinned app
        /// </summary>
        public string PinnedAppName
        {
            get { return (string)GetValue(PinnedAppNameProperty); }
            set { SetValue(PinnedAppNameProperty, value); }
        }

        /// <summary>
        /// Identifies the UnpinnedAppName bindable property
        /// </summary>
        public static readonly BindableProperty UnpinnedAppNameProperty = BindableProperty.Create("UnpinnedAppName", typeof(string), typeof(FooterPinStatus), null);

        /// <summary>
        /// Gets or sets name of unpinned app
        /// </summary>
        public string UnpinnedAppName
        {
            get { return (string)GetValue(UnpinnedAppNameProperty); }
            set { SetValue(UnpinnedAppNameProperty, value); }
        }

        /// <summary>
        /// Identifies the ButtonPinDoneCommand bindable property
        /// </summary>
        public static readonly BindableProperty ButtonPinDoneCommandProperty = BindableProperty.Create("ButtonPinDoneCommand", typeof(Command), typeof(FooterPinStatus), default(Command));

        /// <summary>
        /// Gets or sets ButtonPinDoneCommand
        /// </summary>
        public ICommand ButtonPinDoneCommand
        {
            get { return (ICommand)GetValue(ButtonPinDoneCommandProperty); }
            set { SetValue(ButtonPinDoneCommandProperty, value); }
        }

        /// <summary>
        /// Identifies the IsNoApps bindable property
        /// </summary>
        public static readonly BindableProperty IsNoAppsProperty = BindableProperty.Create("IsNoApps", typeof(bool), typeof(FooterPinStatus), true);

        /// <summary>
        /// Gets or sets the value of whether there is no apps or not
        /// </summary>
        public bool IsNoApps
        {
            get { return (bool)GetValue(IsNoAppsProperty); }
            set { SetValue(IsNoAppsProperty, value); }
        }

        /// <summary>
        /// A constructor
        /// </summary>
        public FooterPinStatus()
        {
            InitializeComponent();

            CreateDoneButton();
            CreateFooterAdditionalText();

            pinnedAppCount = SumOfCheckedApp;
        }

        /// <summary>
        /// Creates Labels and Container
        /// </summary>
        private void CreateFooterAdditionalText()
        {
            SetBinding(FooterPinStatus.PinnedAppNameProperty, new Binding("PinnedAppName"));
            SetBinding(FooterPinStatus.UnpinnedAppNameProperty, new Binding("UnpinnedAppName"));

            additionalInfo = new StackLayout()
            {
                Orientation = StackOrientation.Horizontal,
                Spacing = SizeUtils.GetWidthSize(8),
                HorizontalOptions = LayoutOptions.Start,
                Opacity = 0.0
            };

            this.Children.Add(additionalInfo,
                heightConstraint: Constraint.Constant(SizeUtils.GetHeightSize(128)),
                widthConstraint: Constraint.Constant(SizeUtils.GetWidthSize(600)),
                yConstraint: Constraint.Constant(SizeUtils.GetHeightSize(662)),
                xConstraint: Constraint.Constant(SizeUtils.GetWidthSize(96)));

            additionalInfo.IsVisible = false;

            AppNameLabel = new Xamarin.Forms.Label()
            {
                HeightRequest = SizeUtils.GetHeightSize(36),
                FontSize = SizeUtils.GetFontSize(32),
                FontFamily = "BreezeSans",
                TextColor = Color.White,
                Opacity = 0.7,
                HorizontalTextAlignment = TextAlignment.Start,
            };
            AppNameLabel.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Medium);

            AfterLabel = new Xamarin.Forms.Label()
            {
                HeightRequest = SizeUtils.GetHeightSize(36),
                FontSize = SizeUtils.GetFontSize(32),
                FontFamily = "BreezeSans",
                TextColor = Color.White,
                Opacity = 0.7,
                HorizontalTextAlignment = TextAlignment.Start
            };
            AfterLabel.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Light);

            PropertyChanged += FooterPinStatusPropertyChanged;
        }

        /// <summary>
        /// Creates Done Button
        /// </summary>
        private void CreateDoneButton()
        {
            DoneButton = new Button()
            {
                Text = "Done",
                FontSize = SizeUtils.GetFontSize(28),
                IsEnabled = !IsNoApps
            };

            DoneButton.Clicked += DoneButtonClicked;

            this.Children.Add(DoneButton,
                heightConstraint: Constraint.Constant(SizeUtils.GetHeightSize(80)),
                widthConstraint: Constraint.Constant(SizeUtils.GetWidthSize(300)),
                yConstraint: Constraint.Constant(SizeUtils.GetHeightSize(662)),
                xConstraint: Constraint.Constant(SizeUtils.GetWidthSize(96 + 1332 + 96)));
        }

        private void DoneButtonClicked(object sender, System.EventArgs e)
        {
            ButtonPinDoneCommand?.Execute("");
        }

        /// <summary>
        /// This method is called when the properties of FooterPinStatus is changed
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when Property is changed</param>
        private void FooterPinStatusPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Equals("SumOfCheckedApp"))
            {
                if (pinnedAppCount > SumOfCheckedApp)
                {
                    AppNameLabel.Text = UnpinnedAppName;
                    AfterLabel.Text = "is Unpinned";
                }
                else
                {
                    AppNameLabel.Text = PinnedAppName;
                    AfterLabel.Text = "is Pinned";
                }

                if (AppNameLabel.Text == null)
                {
                    pinnedAppCount = SumOfCheckedApp;
                    return;
                }

                additionalInfo.Opacity = 0;
                additionalInfo.Children.Add(AppNameLabel);
                additionalInfo.Children.Add(AfterLabel);
                additionalInfo.IsVisible = true;
                var animation = new Animation();

                additionalInfo.FadeTo(1, 334);
                pinnedAppCount = SumOfCheckedApp;
            }

            if (e.PropertyName == "IsNoApps")
            {
                DoneButton.IsEnabled = !IsNoApps;
            }
        }
    }
}
